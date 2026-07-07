namespace P8TOP8
{
    partial class DbMigration
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.gbSource = new System.Windows.Forms.GroupBox();
            this.lblCsv = new System.Windows.Forms.Label();
            this.txtCsvPath = new System.Windows.Forms.TextBox();
            this.btnBrowseCsv = new System.Windows.Forms.Button();
            this.gbConnDetails = new System.Windows.Forms.GroupBox();
            this.lblDatabaseType = new System.Windows.Forms.Label();
            this.cmbDatabaseType = new System.Windows.Forms.ComboBox();
            this.lblServer = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblDbName = new System.Windows.Forms.Label();
            this.txtDbName = new System.Windows.Forms.TextBox();
            this.lblTableName = new System.Windows.Forms.Label();
            this.txtTableName = new System.Windows.Forms.TextBox();
            this.lblUserId = new System.Windows.Forms.Label();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.gbActions = new System.Windows.Forms.GroupBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.btnStartMigration = new System.Windows.Forms.Button();
            this.progressBarMigration = new System.Windows.Forms.ProgressBar();
            this.lblMigrationStatus = new System.Windows.Forms.Label();
            this.bgWorker = new System.ComponentModel.BackgroundWorker();
            this.gbSource.SuspendLayout();
            this.gbConnDetails.SuspendLayout();
            this.gbActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Verdana", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.Purple;
            this.lblHeader.Location = new System.Drawing.Point(279, 54);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(329, 23);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "CSV to Database Data Import";
            // 
            // gbSource
            // 
            this.gbSource.Controls.Add(this.lblCsv);
            this.gbSource.Controls.Add(this.txtCsvPath);
            this.gbSource.Controls.Add(this.btnBrowseCsv);
            this.gbSource.Font = new System.Drawing.Font("Verdana", 8.75F, System.Drawing.FontStyle.Bold);
            this.gbSource.ForeColor = System.Drawing.Color.Black;
            this.gbSource.Location = new System.Drawing.Point(279, 94);
            this.gbSource.Name = "gbSource";
            this.gbSource.Size = new System.Drawing.Size(660, 75);
            this.gbSource.TabIndex = 1;
            this.gbSource.TabStop = false;
            this.gbSource.Text = "CSV Source File";
            // 
            // lblCsv
            // 
            this.lblCsv.AutoSize = true;
            this.lblCsv.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCsv.Location = new System.Drawing.Point(15, 31);
            this.lblCsv.Name = "lblCsv";
            this.lblCsv.Size = new System.Drawing.Size(104, 14);
            this.lblCsv.TabIndex = 0;
            this.lblCsv.Text = "Select CSV File:";
            // 
            // txtCsvPath
            // 
            this.txtCsvPath.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtCsvPath.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtCsvPath.Location = new System.Drawing.Point(120, 27);
            this.txtCsvPath.Name = "txtCsvPath";
            this.txtCsvPath.ReadOnly = true;
            this.txtCsvPath.Size = new System.Drawing.Size(410, 22);
            this.txtCsvPath.TabIndex = 1;
            // 
            // btnBrowseCsv
            // 
            this.btnBrowseCsv.BackColor = System.Drawing.Color.Purple;
            this.btnBrowseCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseCsv.FlatAppearance.BorderSize = 0;
            this.btnBrowseCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseCsv.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseCsv.ForeColor = System.Drawing.Color.White;
            this.btnBrowseCsv.Location = new System.Drawing.Point(545, 25);
            this.btnBrowseCsv.Name = "btnBrowseCsv";
            this.btnBrowseCsv.Size = new System.Drawing.Size(95, 26);
            this.btnBrowseCsv.TabIndex = 2;
            this.btnBrowseCsv.Text = "Browse...";
            this.btnBrowseCsv.UseVisualStyleBackColor = false;
            this.btnBrowseCsv.Click += new System.EventHandler(this.btnBrowseCsv_Click);
            // 
            // gbConnDetails
            // 
            this.gbConnDetails.Controls.Add(this.lblDatabaseType);
            this.gbConnDetails.Controls.Add(this.cmbDatabaseType);
            this.gbConnDetails.Controls.Add(this.lblServer);
            this.gbConnDetails.Controls.Add(this.txtServer);
            this.gbConnDetails.Controls.Add(this.lblPort);
            this.gbConnDetails.Controls.Add(this.txtPort);
            this.gbConnDetails.Controls.Add(this.lblDbName);
            this.gbConnDetails.Controls.Add(this.txtDbName);
            this.gbConnDetails.Controls.Add(this.lblTableName);
            this.gbConnDetails.Controls.Add(this.txtTableName);
            this.gbConnDetails.Controls.Add(this.lblUserId);
            this.gbConnDetails.Controls.Add(this.txtUserId);
            this.gbConnDetails.Controls.Add(this.lblPassword);
            this.gbConnDetails.Controls.Add(this.txtPassword);
            this.gbConnDetails.Font = new System.Drawing.Font("Verdana", 8.75F, System.Drawing.FontStyle.Bold);
            this.gbConnDetails.ForeColor = System.Drawing.Color.Black;
            this.gbConnDetails.Location = new System.Drawing.Point(279, 179);
            this.gbConnDetails.Name = "gbConnDetails";
            this.gbConnDetails.Size = new System.Drawing.Size(660, 215);
            this.gbConnDetails.TabIndex = 2;
            this.gbConnDetails.TabStop = false;
            this.gbConnDetails.Text = "Database Destination Details";
            // 
            // lblDatabaseType
            // 
            this.lblDatabaseType.AutoSize = true;
            this.lblDatabaseType.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblDatabaseType.Location = new System.Drawing.Point(15, 30);
            this.lblDatabaseType.Name = "lblDatabaseType";
            this.lblDatabaseType.Size = new System.Drawing.Size(106, 14);
            this.lblDatabaseType.TabIndex = 0;
            this.lblDatabaseType.Text = "Database Type:";
            // 
            // cmbDatabaseType
            // 
            this.cmbDatabaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDatabaseType.Font = new System.Drawing.Font("Verdana", 9F);
            this.cmbDatabaseType.FormattingEnabled = true;
            this.cmbDatabaseType.Location = new System.Drawing.Point(140, 27);
            this.cmbDatabaseType.Name = "cmbDatabaseType";
            this.cmbDatabaseType.Size = new System.Drawing.Size(180, 22);
            this.cmbDatabaseType.TabIndex = 1;
            this.cmbDatabaseType.SelectedIndexChanged += new System.EventHandler(this.cmbDatabaseType_SelectedIndexChanged);
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblServer.Location = new System.Drawing.Point(15, 70);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(87, 14);
            this.lblServer.TabIndex = 2;
            this.lblServer.Text = "Server/Host:";
            // 
            // txtServer
            // 
            this.txtServer.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtServer.Location = new System.Drawing.Point(140, 67);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(180, 22);
            this.txtServer.TabIndex = 3;
            this.txtServer.TextChanged += new System.EventHandler(this.ConnectionDetail_TextChanged);
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblPort.Location = new System.Drawing.Point(340, 70);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(38, 14);
            this.lblPort.TabIndex = 4;
            this.lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            this.txtPort.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtPort.Location = new System.Drawing.Point(450, 67);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(190, 22);
            this.txtPort.TabIndex = 5;
            this.txtPort.TextChanged += new System.EventHandler(this.ConnectionDetail_TextChanged);
            // 
            // lblDbName
            // 
            this.lblDbName.AutoSize = true;
            this.lblDbName.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblDbName.Location = new System.Drawing.Point(15, 110);
            this.lblDbName.Name = "lblDbName";
            this.lblDbName.Size = new System.Drawing.Size(113, 14);
            this.lblDbName.TabIndex = 6;
            this.lblDbName.Text = "Database Name:";
            // 
            // txtDbName
            // 
            this.txtDbName.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtDbName.Location = new System.Drawing.Point(140, 107);
            this.txtDbName.Name = "txtDbName";
            this.txtDbName.Size = new System.Drawing.Size(180, 22);
            this.txtDbName.TabIndex = 7;
            this.txtDbName.TextChanged += new System.EventHandler(this.ConnectionDetail_TextChanged);
            // 
            // lblTableName
            // 
            this.lblTableName.AutoSize = true;
            this.lblTableName.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblTableName.Location = new System.Drawing.Point(340, 110);
            this.lblTableName.Name = "lblTableName";
            this.lblTableName.Size = new System.Drawing.Size(89, 14);
            this.lblTableName.TabIndex = 8;
            this.lblTableName.Text = "Target Table:";
            // 
            // txtTableName
            // 
            this.txtTableName.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtTableName.Location = new System.Drawing.Point(450, 107);
            this.txtTableName.Name = "txtTableName";
            this.txtTableName.Size = new System.Drawing.Size(190, 22);
            this.txtTableName.TabIndex = 9;
            // 
            // lblUserId
            // 
            this.lblUserId.AutoSize = true;
            this.lblUserId.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblUserId.Location = new System.Drawing.Point(15, 150);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(59, 14);
            this.lblUserId.TabIndex = 10;
            this.lblUserId.Text = "User ID:";
            // 
            // txtUserId
            // 
            this.txtUserId.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtUserId.Location = new System.Drawing.Point(140, 147);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Size = new System.Drawing.Size(180, 22);
            this.txtUserId.TabIndex = 11;
            this.txtUserId.TextChanged += new System.EventHandler(this.ConnectionDetail_TextChanged);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblPassword.Location = new System.Drawing.Point(340, 150);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(74, 14);
            this.lblPassword.TabIndex = 12;
            this.lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtPassword.Location = new System.Drawing.Point(450, 147);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(190, 22);
            this.txtPassword.TabIndex = 13;
            this.txtPassword.TextChanged += new System.EventHandler(this.ConnectionDetail_TextChanged);
            // 
            // gbActions
            // 
            this.gbActions.Controls.Add(this.btnTestConnection);
            this.gbActions.Controls.Add(this.lblConnectionStatus);
            this.gbActions.Controls.Add(this.btnStartMigration);
            this.gbActions.Controls.Add(this.progressBarMigration);
            this.gbActions.Controls.Add(this.lblMigrationStatus);
            this.gbActions.Font = new System.Drawing.Font("Verdana", 8.75F, System.Drawing.FontStyle.Bold);
            this.gbActions.ForeColor = System.Drawing.Color.Black;
            this.gbActions.Location = new System.Drawing.Point(279, 404);
            this.gbActions.Name = "gbActions";
            this.gbActions.Size = new System.Drawing.Size(660, 135);
            this.gbActions.TabIndex = 3;
            this.gbActions.TabStop = false;
            this.gbActions.Text = "Migration Actions & Progress";
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.BackColor = System.Drawing.Color.Purple;
            this.btnTestConnection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestConnection.FlatAppearance.BorderSize = 0;
            this.btnTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestConnection.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnTestConnection.ForeColor = System.Drawing.Color.White;
            this.btnTestConnection.Location = new System.Drawing.Point(15, 30);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(140, 28);
            this.btnTestConnection.TabIndex = 0;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = false;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.AutoSize = true;
            this.lblConnectionStatus.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.lblConnectionStatus.Location = new System.Drawing.Point(170, 37);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(0, 14);
            this.lblConnectionStatus.TabIndex = 1;
            // 
            // btnStartMigration
            // 
            this.btnStartMigration.BackColor = System.Drawing.Color.Purple;
            this.btnStartMigration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartMigration.FlatAppearance.BorderSize = 0;
            this.btnStartMigration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartMigration.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnStartMigration.ForeColor = System.Drawing.Color.White;
            this.btnStartMigration.Location = new System.Drawing.Point(15, 75);
            this.btnStartMigration.Name = "btnStartMigration";
            this.btnStartMigration.Size = new System.Drawing.Size(140, 28);
            this.btnStartMigration.TabIndex = 2;
            this.btnStartMigration.Text = "Start Import";
            this.btnStartMigration.UseVisualStyleBackColor = false;
            this.btnStartMigration.Click += new System.EventHandler(this.btnStartMigration_Click);
            // 
            // progressBarMigration
            // 
            this.progressBarMigration.Location = new System.Drawing.Point(170, 78);
            this.progressBarMigration.Name = "progressBarMigration";
            this.progressBarMigration.Size = new System.Drawing.Size(470, 20);
            this.progressBarMigration.TabIndex = 3;
            // 
            // lblMigrationStatus
            // 
            this.lblMigrationStatus.AutoSize = true;
            this.lblMigrationStatus.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Italic);
            this.lblMigrationStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblMigrationStatus.Location = new System.Drawing.Point(170, 105);
            this.lblMigrationStatus.Name = "lblMigrationStatus";
            this.lblMigrationStatus.Size = new System.Drawing.Size(29, 14);
            this.lblMigrationStatus.TabIndex = 4;
            this.lblMigrationStatus.Text = "Idle";
            // 
            // bgWorker
            // 
            this.bgWorker.WorkerReportsProgress = true;
            this.bgWorker.WorkerSupportsCancellation = true;
            this.bgWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgWorker_DoWork);
            this.bgWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgWorker_ProgressChanged);
            this.bgWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgWorker_RunWorkerCompleted);
            // 
            // DbMigration
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gbActions);
            this.Controls.Add(this.gbConnDetails);
            this.Controls.Add(this.gbSource);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "DbMigration";
            this.Size = new System.Drawing.Size(1017, 719);
            this.Load += new System.EventHandler(this.DbMigration_Load);
            this.gbSource.ResumeLayout(false);
            this.gbSource.PerformLayout();
            this.gbConnDetails.ResumeLayout(false);
            this.gbConnDetails.PerformLayout();
            this.gbActions.ResumeLayout(false);
            this.gbActions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox gbSource;
        private System.Windows.Forms.Label lblCsv;
        private System.Windows.Forms.TextBox txtCsvPath;
        private System.Windows.Forms.Button btnBrowseCsv;
        private System.Windows.Forms.GroupBox gbConnDetails;
        private System.Windows.Forms.Label lblDatabaseType;
        private System.Windows.Forms.ComboBox cmbDatabaseType;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblDbName;
        private System.Windows.Forms.TextBox txtDbName;
        private System.Windows.Forms.Label lblTableName;
        private System.Windows.Forms.TextBox txtTableName;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.GroupBox gbActions;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Button btnStartMigration;
        private System.Windows.Forms.ProgressBar progressBarMigration;
        private System.Windows.Forms.Label lblMigrationStatus;
        private System.ComponentModel.BackgroundWorker bgWorker;
    }
}


