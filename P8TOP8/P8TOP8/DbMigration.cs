using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Npgsql;
using P8TOP8.Logger;
using P8TOP8.BusinessObjects;

namespace P8TOP8
{
    public partial class DbMigration : UserControl
    {
        private string connString = "";
        private bool isConnectionTested = false;

        public DbMigration()
        {
            InitializeComponent();
        }

        private void DbMigration_Load(object sender, EventArgs e)
        {
            cmbDatabaseType.Items.Add("SQL Server");
            cmbDatabaseType.Items.Add("PostgreSQL");
            cmbDatabaseType.Items.Add("Oracle");
            cmbDatabaseType.Items.Add("IBM DB2");
            cmbDatabaseType.SelectedIndex = 0;

            btnStartMigration.Enabled = false;
            progressBarMigration.Visible = false;
            lblMigrationStatus.Text = "Idle";
        }

        private void cmbDatabaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDb = cmbDatabaseType.SelectedItem.ToString();
            // Suggest default ports
            if (selectedDb == "SQL Server")
                txtPort.Text = "1433";
            else if (selectedDb == "PostgreSQL")
                txtPort.Text = "5432";
            else if (selectedDb == "Oracle")
                txtPort.Text = "1521";
            else if (selectedDb == "IBM DB2")
                txtPort.Text = "50000";

            ResetConnectionTest();
        }

        private void btnBrowseCsv_Click(object sender, EventArgs e)
        {
            string selectedPath = null;
            System.Threading.Thread thread = new System.Threading.Thread(() =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    ofd.Title = "Select CSV File";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        selectedPath = ofd.FileName;
                    }
                }
            });
            thread.SetApartmentState(System.Threading.ApartmentState.STA);
            thread.Start();
            thread.Join();

            if (!string.IsNullOrEmpty(selectedPath))
            {
                txtCsvPath.Text = selectedPath;
                // Auto-fill target table name
                string fileName = Path.GetFileNameWithoutExtension(selectedPath);
                txtTableName.Text = CleanIdentifier(fileName);
            }
        }


        private void ResetConnectionTest()
        {
            isConnectionTested = false;
            btnStartMigration.Enabled = false;
            lblConnectionStatus.Text = "";
        }

        private void ConnectionDetail_TextChanged(object sender, EventArgs e)
        {
            ResetConnectionTest();
        }

        private string CleanIdentifier(string rawName)
        {
            if (string.IsNullOrEmpty(rawName)) return "table_data";
            rawName = rawName.Trim();
            StringBuilder sb = new StringBuilder();
            foreach (char c in rawName)
            {
                if (char.IsLetterOrDigit(c))
                    sb.Append(c);
                else if (sb.Length > 0 && sb[sb.Length - 1] != '_')
                    sb.Append('_');
            }
            string cleaned = sb.ToString().Trim('_');
            if (string.IsNullOrEmpty(cleaned)) cleaned = "table_data";

            // Table/Column name cannot start with a digit in SQL
            if (char.IsDigit(cleaned[0]))
                cleaned = "t_" + cleaned;

            if (cleaned.Length > 120)
                cleaned = cleaned.Substring(0, 120);

            return cleaned.ToLower();
        }

        private IDbConnection CreateConnection(string dbType, string connectionString)
        {
            if (dbType == "SQL Server")
                return new SqlConnection(connectionString);
            else if (dbType == "PostgreSQL")
                return new NpgsqlConnection(connectionString);
            else if (dbType == "Oracle")
                return new Oracle.DataAccess.Client.OracleConnection(connectionString);
            else if (dbType == "IBM DB2")
                return new IBM.Data.DB2.DB2Connection(connectionString);
            
            throw new NotSupportedException("Database type not supported.");
        }

        private string BuildConnectionString()
        {
            string dbType = cmbDatabaseType.SelectedItem.ToString();
            string host = txtServer.Text.Trim();
            string port = txtPort.Text.Trim();
            string dbName = txtDbName.Text.Trim();
            string user = txtUserId.Text.Trim();
            string pwd = txtPassword.Text;

            switch (dbType)
            {
                case "SQL Server":
                    string serverVal = host;
                    if (!string.IsNullOrEmpty(port) && port != "1433")
                    {
                        serverVal = host + "," + port;
                    }
                    if (string.IsNullOrEmpty(user))
                    {
                        return string.Format("Server={0};Database={1};Integrated Security=True;", serverVal, dbName);
                    }
                    else
                    {
                        return string.Format("Server={0};Database={1};User Id={2};Password={3};", serverVal, dbName, user, pwd);
                    }
                case "PostgreSQL":
                    return string.Format("Host={0};Port={1};Database={2};Username={3};Password={4};", host, port, dbName, user, pwd);
                case "Oracle":
                    return string.Format("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={0})(PORT={1}))(CONNECT_DATA=(SERVICE_NAME={2})));User Id={3};Password={4};", host, port, dbName, user, pwd);
                case "IBM DB2":
                    return string.Format("Server={0}:{1};Database={2};UID={3};PWD={4};", host, port, dbName, user, pwd);
                default:
                    return "";
            }
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            lblConnectionStatus.ForeColor = Color.Orange;
            lblConnectionStatus.Text = "Testing Connection...";
            lblConnectionStatus.Refresh();

            try
            {
                connString = BuildConnectionString();
                string dbType = cmbDatabaseType.SelectedItem.ToString();

                using (IDbConnection conn = CreateConnection(dbType, connString))
                {
                    conn.Open();
                    lblConnectionStatus.ForeColor = Color.Green;
                    lblConnectionStatus.Text = "Connection Successful!";
                    isConnectionTested = true;
                    btnStartMigration.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                lblConnectionStatus.ForeColor = Color.Red;
                lblConnectionStatus.Text = "Failed: " + ex.Message;
                LogInfo.RegisterLogInfo("Connection Test Failed: " + ex.Message, "btnTestConnection_Click", "DbMigration", 1);
                isConnectionTested = false;
                btnStartMigration.Enabled = false;
            }
        }

        private void btnStartMigration_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCsvPath.Text) || !File.Exists(txtCsvPath.Text))
            {
                MessageBox.Show("Please select a valid CSV file first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(txtTableName.Text.Trim()))
            {
                MessageBox.Show("Please enter a target table name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!isConnectionTested)
            {
                MessageBox.Show("Please test the connection successfully first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnBrowseCsv.Enabled = false;
            cmbDatabaseType.Enabled = false;
            gbConnDetails.Enabled = false;
            btnTestConnection.Enabled = false;
            btnStartMigration.Enabled = false;

            progressBarMigration.Visible = true;
            progressBarMigration.Value = 0;
            lblMigrationStatus.Text = "Starting migration...";

            bgWorker.RunWorkerAsync(new MigrationArgs
            {
                CsvPath = txtCsvPath.Text,
                DatabaseType = cmbDatabaseType.SelectedItem.ToString(),
                ConnectionString = connString,
                TableName = txtTableName.Text.Trim()
            });
        }

        private static string[] SplitCsvLine(string line, char delimiter = ',')
        {
            List<string> result = new List<string>();
            StringBuilder curVal = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == delimiter && !inQuotes)
                {
                    result.Add(curVal.ToString());
                    curVal.Clear();
                }
                else
                {
                    curVal.Append(c);
                }
            }
            result.Add(curVal.ToString()); // add the last value
            return result.ToArray();
        }

        private bool TableExists(IDbConnection conn, string tableName)
        {
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT 1 FROM " + tableName + " WHERE 1=0";
                    cmd.ExecuteScalar();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private class MigrationArgs
        {
            public string CsvPath { get; set; }
            public string DatabaseType { get; set; }
            public string ConnectionString { get; set; }
            public string TableName { get; set; }
        }

        private void bgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            MigrationArgs args = (MigrationArgs)e.Argument;
            string csvPath = args.CsvPath;
            string dbType = args.DatabaseType;
            string connStr = args.ConnectionString;
            string tableName = args.TableName;

            List<string> lines = new List<string>();
            using (var reader = new StreamReader(csvPath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            if (lines.Count == 0)
            {
                throw new Exception("The selected CSV file is empty.");
            }

            int tabCount = 0, commaCount = 0;
            foreach (char c in lines[0])
            {
                if (c == '\t') tabCount++;
                else if (c == ',') commaCount++;
            }
            char delimiter = tabCount > commaCount ? '\t' : ',';

            string[] headers = SplitCsvLine(lines[0], delimiter);
            string[] cleanHeaders = new string[headers.Length];
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < headers.Length; i++)
            {
                string baseName = CleanIdentifier(headers[i]);
                string uniqueName = baseName;
                int counter = 1;
                while (seen.Contains(uniqueName))
                {
                    uniqueName = baseName + "_" + counter;
                    counter++;
                }
                seen.Add(uniqueName);
                cleanHeaders[i] = uniqueName;
            }

            using (IDbConnection conn = CreateConnection(dbType, connStr))
            {
                conn.Open();

                // Check and create table
                if (!TableExists(conn, tableName))
                {
                    bgWorker.ReportProgress(0, "Creating table " + tableName + "...");
                    StringBuilder sbCreate = new StringBuilder();
                    sbCreate.AppendFormat("CREATE TABLE {0} (", tableName);
                    for (int i = 0; i < cleanHeaders.Length; i++)
                    {
                        string colType = (dbType == "PostgreSQL") ? "TEXT" : "VARCHAR(500)";
                        sbCreate.AppendFormat("{0} {1}", cleanHeaders[i], colType);
                        if (i < cleanHeaders.Length - 1)
                            sbCreate.Append(", ");
                    }
                    sbCreate.Append(")");

                    using (var cmdCreate = conn.CreateCommand())
                    {
                        cmdCreate.CommandText = sbCreate.ToString();
                        cmdCreate.ExecuteNonQuery();
                    }
                }

                // Prepare Insert Statement
                StringBuilder sbInsert = new StringBuilder();
                sbInsert.AppendFormat("INSERT INTO {0} (", tableName);
                for (int i = 0; i < cleanHeaders.Length; i++)
                {
                    sbInsert.Append(cleanHeaders[i]);
                    if (i < cleanHeaders.Length - 1)
                        sbInsert.Append(", ");
                }
                sbInsert.Append(") VALUES (");
                for (int i = 0; i < cleanHeaders.Length; i++)
                {
                    string paramPrefix = (dbType == "Oracle") ? ":" : "@";
                    sbInsert.AppendFormat("{0}p{1}", paramPrefix, i);
                    if (i < cleanHeaders.Length - 1)
                        sbInsert.Append(", ");
                }
                sbInsert.Append(")");

                // Start Insertion
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int insertedCount = 0;
                        int totalLines = lines.Count - 1;

                        for (int lineIndex = 1; lineIndex < lines.Count; lineIndex++)
                        {
                            if (bgWorker.CancellationPending)
                            {
                                transaction.Rollback();
                                e.Cancel = true;
                                return;
                            }

                            string[] values = SplitCsvLine(lines[lineIndex], delimiter);
                            using (var cmdInsert = conn.CreateCommand())
                            {
                                cmdInsert.CommandText = sbInsert.ToString();
                                cmdInsert.Transaction = transaction;

                                for (int i = 0; i < cleanHeaders.Length; i++)
                                {
                                    var param = cmdInsert.CreateParameter();
                                    param.ParameterName = string.Format("p{0}", i);
                                    param.Value = (i < values.Length) ? (object)values[i] : DBNull.Value;
                                    cmdInsert.Parameters.Add(param);
                                }

                                cmdInsert.ExecuteNonQuery();
                            }

                            insertedCount++;
                            if (insertedCount % 10 == 0 || insertedCount == totalLines)
                            {
                                int percentage = (int)((double)insertedCount / totalLines * 100);
                                bgWorker.ReportProgress(percentage, string.Format("Migrated row {0} of {1}...", insertedCount, totalLines));
                            }
                        }

                        transaction.Commit();
                        e.Result = insertedCount;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void bgWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBarMigration.Value = e.ProgressPercentage;
            lblMigrationStatus.Text = e.UserState.ToString();
        }

        private void bgWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btnBrowseCsv.Enabled = true;
            cmbDatabaseType.Enabled = true;
            gbConnDetails.Enabled = true;
            btnTestConnection.Enabled = true;
            btnStartMigration.Enabled = isConnectionTested;

            if (e.Error != null)
            {
                progressBarMigration.Visible = false;
                lblMigrationStatus.ForeColor = Color.Red;
                lblMigrationStatus.Text = "Migration Failed: " + e.Error.Message;
                MessageBox.Show("Migration failed with error:\n" + e.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (e.Cancelled)
            {
                progressBarMigration.Visible = false;
                lblMigrationStatus.ForeColor = Color.Orange;
                lblMigrationStatus.Text = "Migration Cancelled.";
            }
            else
            {
                progressBarMigration.Value = 100;
                lblMigrationStatus.ForeColor = Color.Green;
                lblMigrationStatus.Text = string.Format("Migration Completed! Total {0} records imported.", e.Result);
                MessageBox.Show(string.Format("Success! {0} records imported successfully.", e.Result), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
