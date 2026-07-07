namespace P8TOP8
{
    partial class Configurations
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
            this.grpbConfigurations = new System.Windows.Forms.GroupBox();
            this.cmdSourcesystem = new System.Windows.Forms.ComboBox();
            this.pnlISConfiguration = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtPortNumber = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textDatabasename = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnDBTestConnection = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.txtDataSource = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUserId = new System.Windows.Forms.Label();
            this.lblDataSource = new System.Windows.Forms.Label();
            this.btnISSave = new System.Windows.Forms.Button();
            this.pnlFemConfigurations = new System.Windows.Forms.Panel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtObjectStore2 = new System.Windows.Forms.TextBox();
            this.txtMtomUrl2 = new System.Windows.Forms.TextBox();
            this.btnFemDestinationTest = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtFemUserName2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFemPassword2 = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtObjectStore = new System.Windows.Forms.TextBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.lblObjectStore = new System.Windows.Forms.Label();
            this.txtFemPassword = new System.Windows.Forms.TextBox();
            this.txtFemUserName = new System.Windows.Forms.TextBox();
            this.txtMtomUrl = new System.Windows.Forms.TextBox();
            this.lblFemPassword = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblMtom = new System.Windows.Forms.Label();
            this.btnFemSave = new System.Windows.Forms.Button();
            this.lblSourceSytem = new System.Windows.Forms.Label();
            this.grpbConfigurations.SuspendLayout();
            this.pnlISConfiguration.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlFemConfigurations.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpbConfigurations
            // 
            this.grpbConfigurations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpbConfigurations.Controls.Add(this.cmdSourcesystem);
            this.grpbConfigurations.Controls.Add(this.pnlISConfiguration);
            this.grpbConfigurations.Controls.Add(this.pnlFemConfigurations);
            this.grpbConfigurations.Controls.Add(this.lblSourceSytem);
            this.grpbConfigurations.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.grpbConfigurations.Location = new System.Drawing.Point(213, 65);
            this.grpbConfigurations.Name = "grpbConfigurations";
            this.grpbConfigurations.Size = new System.Drawing.Size(787, 596);
            this.grpbConfigurations.TabIndex = 0;
            this.grpbConfigurations.TabStop = false;
            // 
            // cmdSourcesystem
            // 
            this.cmdSourcesystem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSourcesystem.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmdSourcesystem.FormattingEnabled = true;
            this.cmdSourcesystem.Items.AddRange(new object[] {
            "Source / Target",
            "Database"});
            this.cmdSourcesystem.Location = new System.Drawing.Point(382, 31);
            this.cmdSourcesystem.Name = "cmdSourcesystem";
            this.cmdSourcesystem.Size = new System.Drawing.Size(180, 29);
            this.cmdSourcesystem.TabIndex = 72;
            this.cmdSourcesystem.SelectedIndexChanged += new System.EventHandler(this.cmdSourcesystem_SelectedIndexChanged);
            // 
            // pnlISConfiguration
            // 
            this.pnlISConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlISConfiguration.Controls.Add(this.groupBox1);
            this.pnlISConfiguration.Controls.Add(this.btnISSave);
            this.pnlISConfiguration.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.pnlISConfiguration.Location = new System.Drawing.Point(112, 85);
            this.pnlISConfiguration.Name = "pnlISConfiguration";
            this.pnlISConfiguration.Size = new System.Drawing.Size(614, 427);
            this.pnlISConfiguration.TabIndex = 73;
            this.pnlISConfiguration.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.txtPortNumber);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textDatabasename);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btnDBTestConnection);
            this.groupBox1.Controls.Add(this.txtPassword);
            this.groupBox1.Controls.Add(this.txtUserId);
            this.groupBox1.Controls.Add(this.txtDataSource);
            this.groupBox1.Controls.Add(this.lblPassword);
            this.groupBox1.Controls.Add(this.lblUserId);
            this.groupBox1.Controls.Add(this.lblDataSource);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Navy;
            this.groupBox1.Location = new System.Drawing.Point(41, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(543, 340);
            this.groupBox1.TabIndex = 67;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Database ";
            // 
            // txtPortNumber
            // 
            this.txtPortNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPortNumber.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPortNumber.Location = new System.Drawing.Point(236, 214);
            this.txtPortNumber.Name = "txtPortNumber";
            this.txtPortNumber.Size = new System.Drawing.Size(194, 29);
            this.txtPortNumber.TabIndex = 74;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Navy;
            this.label6.Location = new System.Drawing.Point(119, 217);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 20);
            this.label6.TabIndex = 73;
            this.label6.Text = "PortNumber :";
            // 
            // textDatabasename
            // 
            this.textDatabasename.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textDatabasename.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.textDatabasename.Location = new System.Drawing.Point(235, 69);
            this.textDatabasename.Name = "textDatabasename";
            this.textDatabasename.Size = new System.Drawing.Size(194, 29);
            this.textDatabasename.TabIndex = 72;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Navy;
            this.label5.Location = new System.Drawing.Point(101, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 20);
            this.label5.TabIndex = 71;
            this.label5.Text = "DatabaseName :";
            // 
            // btnDBTestConnection
            // 
            this.btnDBTestConnection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDBTestConnection.BackColor = System.Drawing.Color.Purple;
            this.btnDBTestConnection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDBTestConnection.FlatAppearance.BorderSize = 0;
            this.btnDBTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDBTestConnection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDBTestConnection.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnDBTestConnection.Location = new System.Drawing.Point(225, 282);
            this.btnDBTestConnection.Name = "btnDBTestConnection";
            this.btnDBTestConnection.Size = new System.Drawing.Size(89, 37);
            this.btnDBTestConnection.TabIndex = 70;
            this.btnDBTestConnection.Text = "Test Connection";
            this.btnDBTestConnection.UseVisualStyleBackColor = false;
            this.btnDBTestConnection.Click += new System.EventHandler(this.btnDBTestConnection_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPassword.Location = new System.Drawing.Point(238, 166);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(194, 29);
            this.txtPassword.TabIndex = 64;
            // 
            // txtUserId
            // 
            this.txtUserId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUserId.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtUserId.Location = new System.Drawing.Point(236, 117);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Size = new System.Drawing.Size(194, 29);
            this.txtUserId.TabIndex = 63;
            // 
            // txtDataSource
            // 
            this.txtDataSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDataSource.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtDataSource.Location = new System.Drawing.Point(235, 24);
            this.txtDataSource.Name = "txtDataSource";
            this.txtDataSource.Size = new System.Drawing.Size(194, 29);
            this.txtDataSource.TabIndex = 61;
            // 
            // lblPassword
            // 
            this.lblPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.Navy;
            this.lblPassword.Location = new System.Drawing.Point(135, 168);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(77, 20);
            this.lblPassword.TabIndex = 59;
            this.lblPassword.Text = "Password :";
            // 
            // lblUserId
            // 
            this.lblUserId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserId.AutoSize = true;
            this.lblUserId.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserId.ForeColor = System.Drawing.Color.Navy;
            this.lblUserId.Location = new System.Drawing.Point(152, 119);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(60, 20);
            this.lblUserId.TabIndex = 58;
            this.lblUserId.Text = "UserID :";
            // 
            // lblDataSource
            // 
            this.lblDataSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDataSource.AutoSize = true;
            this.lblDataSource.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataSource.ForeColor = System.Drawing.Color.Navy;
            this.lblDataSource.Location = new System.Drawing.Point(127, 26);
            this.lblDataSource.Name = "lblDataSource";
            this.lblDataSource.Size = new System.Drawing.Size(87, 20);
            this.lblDataSource.TabIndex = 57;
            this.lblDataSource.Text = "HostName :";
            // 
            // btnISSave
            // 
            this.btnISSave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnISSave.BackColor = System.Drawing.Color.Purple;
            this.btnISSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnISSave.FlatAppearance.BorderSize = 0;
            this.btnISSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnISSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnISSave.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnISSave.Location = new System.Drawing.Point(272, 363);
            this.btnISSave.Name = "btnISSave";
            this.btnISSave.Size = new System.Drawing.Size(83, 36);
            this.btnISSave.TabIndex = 69;
            this.btnISSave.Text = "Save";
            this.btnISSave.UseVisualStyleBackColor = false;
            this.btnISSave.Click += new System.EventHandler(this.btnISSave_Click);
            // 
            // pnlFemConfigurations
            // 
            this.pnlFemConfigurations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFemConfigurations.Controls.Add(this.groupBox4);
            this.pnlFemConfigurations.Controls.Add(this.groupBox3);
            this.pnlFemConfigurations.Controls.Add(this.btnFemSave);
            this.pnlFemConfigurations.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.pnlFemConfigurations.Location = new System.Drawing.Point(114, 82);
            this.pnlFemConfigurations.Name = "pnlFemConfigurations";
            this.pnlFemConfigurations.Size = new System.Drawing.Size(619, 427);
            this.pnlFemConfigurations.TabIndex = 74;
            this.pnlFemConfigurations.Visible = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.txtObjectStore2);
            this.groupBox4.Controls.Add(this.txtMtomUrl2);
            this.groupBox4.Controls.Add(this.btnFemDestinationTest);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.txtFemUserName2);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.txtFemPassword2);
            this.groupBox4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.ForeColor = System.Drawing.Color.Navy;
            this.groupBox4.Location = new System.Drawing.Point(302, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(316, 297);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Target Details";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(10, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 15);
            this.label2.TabIndex = 77;
            this.label2.Text = "Client Access Key :";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(13, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 15);
            this.label3.TabIndex = 76;
            this.label3.Text = "Container Name :";
            // 
            // txtObjectStore2
            // 
            this.txtObjectStore2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObjectStore2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObjectStore2.Location = new System.Drawing.Point(109, 160);
            this.txtObjectStore2.Name = "txtObjectStore2";
            this.txtObjectStore2.Size = new System.Drawing.Size(195, 29);
            this.txtObjectStore2.TabIndex = 85;
            // 
            // txtMtomUrl2
            // 
            this.txtMtomUrl2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMtomUrl2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMtomUrl2.Location = new System.Drawing.Point(109, 28);
            this.txtMtomUrl2.Name = "txtMtomUrl2";
            this.txtMtomUrl2.Size = new System.Drawing.Size(195, 29);
            this.txtMtomUrl2.TabIndex = 78;
            // 
            // btnFemDestinationTest
            // 
            this.btnFemDestinationTest.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFemDestinationTest.BackColor = System.Drawing.Color.Purple;
            this.btnFemDestinationTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFemDestinationTest.FlatAppearance.BorderSize = 0;
            this.btnFemDestinationTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFemDestinationTest.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFemDestinationTest.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnFemDestinationTest.Location = new System.Drawing.Point(117, 224);
            this.btnFemDestinationTest.Name = "btnFemDestinationTest";
            this.btnFemDestinationTest.Size = new System.Drawing.Size(104, 39);
            this.btnFemDestinationTest.TabIndex = 84;
            this.btnFemDestinationTest.Text = "Test Connection";
            this.btnFemDestinationTest.UseVisualStyleBackColor = false;
            this.btnFemDestinationTest.Visible = false;
            this.btnFemDestinationTest.Click += new System.EventHandler(this.btnFemDestinationTest_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Navy;
            this.label4.Location = new System.Drawing.Point(9, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 15);
            this.label4.TabIndex = 75;
            this.label4.Text = "Azure Con String :";
            // 
            // txtFemUserName2
            // 
            this.txtFemUserName2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFemUserName2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFemUserName2.Location = new System.Drawing.Point(109, 72);
            this.txtFemUserName2.Name = "txtFemUserName2";
            this.txtFemUserName2.Size = new System.Drawing.Size(195, 29);
            this.txtFemUserName2.TabIndex = 79;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(12, 169);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 15);
            this.label1.TabIndex = 83;
            this.label1.Text = "Client Secret Key :";
            // 
            // txtFemPassword2
            // 
            this.txtFemPassword2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFemPassword2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFemPassword2.Location = new System.Drawing.Point(109, 115);
            this.txtFemPassword2.Name = "txtFemPassword2";
            this.txtFemPassword2.PasswordChar = '*';
            this.txtFemPassword2.Size = new System.Drawing.Size(195, 29);
            this.txtFemPassword2.TabIndex = 80;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.txtObjectStore);
            this.groupBox3.Controls.Add(this.btnTestConnection);
            this.groupBox3.Controls.Add(this.lblObjectStore);
            this.groupBox3.Controls.Add(this.txtFemPassword);
            this.groupBox3.Controls.Add(this.txtFemUserName);
            this.groupBox3.Controls.Add(this.txtMtomUrl);
            this.groupBox3.Controls.Add(this.lblFemPassword);
            this.groupBox3.Controls.Add(this.lblUserName);
            this.groupBox3.Controls.Add(this.lblMtom);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.Navy;
            this.groupBox3.Location = new System.Drawing.Point(10, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(286, 297);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Source Details";
            // 
            // txtObjectStore
            // 
            this.txtObjectStore.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObjectStore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObjectStore.Location = new System.Drawing.Point(79, 160);
            this.txtObjectStore.Name = "txtObjectStore";
            this.txtObjectStore.Size = new System.Drawing.Size(197, 29);
            this.txtObjectStore.TabIndex = 85;
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestConnection.BackColor = System.Drawing.Color.Purple;
            this.btnTestConnection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestConnection.FlatAppearance.BorderSize = 0;
            this.btnTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestConnection.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTestConnection.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnTestConnection.Location = new System.Drawing.Point(79, 223);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(107, 43);
            this.btnTestConnection.TabIndex = 84;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = false;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // lblObjectStore
            // 
            this.lblObjectStore.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblObjectStore.AutoSize = true;
            this.lblObjectStore.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObjectStore.ForeColor = System.Drawing.Color.Navy;
            this.lblObjectStore.Location = new System.Drawing.Point(3, 169);
            this.lblObjectStore.Name = "lblObjectStore";
            this.lblObjectStore.Size = new System.Drawing.Size(78, 15);
            this.lblObjectStore.TabIndex = 83;
            this.lblObjectStore.Text = "Object Store :";
            // 
            // txtFemPassword
            // 
            this.txtFemPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFemPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFemPassword.Location = new System.Drawing.Point(79, 115);
            this.txtFemPassword.Name = "txtFemPassword";
            this.txtFemPassword.PasswordChar = '*';
            this.txtFemPassword.Size = new System.Drawing.Size(197, 29);
            this.txtFemPassword.TabIndex = 80;
            // 
            // txtFemUserName
            // 
            this.txtFemUserName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFemUserName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFemUserName.Location = new System.Drawing.Point(79, 72);
            this.txtFemUserName.Name = "txtFemUserName";
            this.txtFemUserName.Size = new System.Drawing.Size(197, 29);
            this.txtFemUserName.TabIndex = 79;
            // 
            // txtMtomUrl
            // 
            this.txtMtomUrl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMtomUrl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMtomUrl.Location = new System.Drawing.Point(79, 28);
            this.txtMtomUrl.Name = "txtMtomUrl";
            this.txtMtomUrl.Size = new System.Drawing.Size(197, 29);
            this.txtMtomUrl.TabIndex = 78;
            // 
            // lblFemPassword
            // 
            this.lblFemPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFemPassword.AutoSize = true;
            this.lblFemPassword.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFemPassword.ForeColor = System.Drawing.Color.Navy;
            this.lblFemPassword.Location = new System.Drawing.Point(18, 124);
            this.lblFemPassword.Name = "lblFemPassword";
            this.lblFemPassword.Size = new System.Drawing.Size(63, 15);
            this.lblFemPassword.TabIndex = 77;
            this.lblFemPassword.Text = "Password :";
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.Navy;
            this.lblUserName.Location = new System.Drawing.Point(13, 81);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(71, 15);
            this.lblUserName.TabIndex = 76;
            this.lblUserName.Text = "User Name :";
            // 
            // lblMtom
            // 
            this.lblMtom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMtom.AutoSize = true;
            this.lblMtom.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMtom.ForeColor = System.Drawing.Color.Navy;
            this.lblMtom.Location = new System.Drawing.Point(13, 37);
            this.lblMtom.Name = "lblMtom";
            this.lblMtom.Size = new System.Drawing.Size(71, 15);
            this.lblMtom.TabIndex = 75;
            this.lblMtom.Text = "MTOM URI :";
            // 
            // btnFemSave
            // 
            this.btnFemSave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFemSave.BackColor = System.Drawing.Color.Purple;
            this.btnFemSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFemSave.FlatAppearance.BorderSize = 0;
            this.btnFemSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFemSave.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFemSave.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnFemSave.Location = new System.Drawing.Point(278, 336);
            this.btnFemSave.Name = "btnFemSave";
            this.btnFemSave.Size = new System.Drawing.Size(87, 44);
            this.btnFemSave.TabIndex = 82;
            this.btnFemSave.Text = "Save";
            this.btnFemSave.UseVisualStyleBackColor = false;
            this.btnFemSave.Click += new System.EventHandler(this.btnFemSave_Click);
            // 
            // lblSourceSytem
            // 
            this.lblSourceSytem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSourceSytem.AutoSize = true;
            this.lblSourceSytem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceSytem.ForeColor = System.Drawing.Color.Navy;
            this.lblSourceSytem.Location = new System.Drawing.Point(285, 36);
            this.lblSourceSytem.Name = "lblSourceSytem";
            this.lblSourceSytem.Size = new System.Drawing.Size(91, 19);
            this.lblSourceSytem.TabIndex = 71;
            this.lblSourceSytem.Text = "Repository :";
            // 
            // Configurations
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grpbConfigurations);
            this.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Configurations";
            this.Size = new System.Drawing.Size(1017, 719);
            this.Load += new System.EventHandler(this.Configurations_Load);
            this.grpbConfigurations.ResumeLayout(false);
            this.grpbConfigurations.PerformLayout();
            this.pnlISConfiguration.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlFemConfigurations.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbConfigurations;
        private System.Windows.Forms.Panel pnlISConfiguration;
        private System.Windows.Forms.Panel pnlFemConfigurations;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtObjectStore;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Label lblObjectStore;
        private System.Windows.Forms.Button btnFemSave;
        private System.Windows.Forms.TextBox txtFemPassword;
        private System.Windows.Forms.TextBox txtFemUserName;
        private System.Windows.Forms.TextBox txtMtomUrl;
        private System.Windows.Forms.Label lblFemPassword;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblMtom;
        private System.Windows.Forms.Button btnISSave;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.TextBox txtDataSource;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.Label lblDataSource;
        private System.Windows.Forms.ComboBox cmdSourcesystem;
        private System.Windows.Forms.Label lblSourceSytem;
        private System.Windows.Forms.Button btnDBTestConnection;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtObjectStore2;
        private System.Windows.Forms.Button btnFemDestinationTest;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFemPassword2;
        private System.Windows.Forms.TextBox txtFemUserName2;
        private System.Windows.Forms.TextBox txtMtomUrl2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textDatabasename;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPortNumber;
        private System.Windows.Forms.Label label6;
    }
}


