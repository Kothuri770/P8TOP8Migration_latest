namespace P8TOP8
{
    partial class DataMigration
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
            this.components = new System.ComponentModel.Container();
            this.tmrGetRecords = new System.Windows.Forms.Timer(this.components);
            this.bgMigration = new System.ComponentModel.BackgroundWorker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtToDate = new System.Windows.Forms.TextBox();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.txtFromDate = new System.Windows.Forms.TextBox();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.btnStartMigration = new FontAwesome.Sharp.IconButton();
            this.btnStopMigration = new FontAwesome.Sharp.IconButton();
            this.cmbTemplate = new System.Windows.Forms.ComboBox();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblDivide = new System.Windows.Forms.Label();
            this.lblProcessingCount = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.pbLoading = new System.Windows.Forms.PictureBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbISDocumentClass = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLoading)).BeginInit();
            this.SuspendLayout();
            // 
            // tmrGetRecords
            // 
            this.tmrGetRecords.Tick += new System.EventHandler(this.tmrGetRecords_Tick);
            // 
            // bgMigration
            // 
            this.bgMigration.WorkerSupportsCancellation = true;
            this.bgMigration.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgMigration_DoWork);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.txtToDate);
            this.groupBox1.Controls.Add(this.dtpToDate);
            this.groupBox1.Controls.Add(this.txtFromDate);
            this.groupBox1.Controls.Add(this.dtpFromDate);
            this.groupBox1.Controls.Add(this.btnStartMigration);
            this.groupBox1.Controls.Add(this.btnStopMigration);
            this.groupBox1.Controls.Add(this.cmbTemplate);
            this.groupBox1.Controls.Add(this.lblTemplate);
            this.groupBox1.Controls.Add(this.lblTotalCount);
            this.groupBox1.Controls.Add(this.lblDivide);
            this.groupBox1.Controls.Add(this.lblProcessingCount);
            this.groupBox1.Controls.Add(this.lblCount);
            this.groupBox1.Controls.Add(this.pbLoading);
            this.groupBox1.Controls.Add(this.lblStatus);
            this.groupBox1.Controls.Add(this.lblToDate);
            this.groupBox1.Controls.Add(this.lblFromDate);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbISDocumentClass);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(268, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(654, 530);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // txtToDate
            // 
            this.txtToDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtToDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtToDate.Location = new System.Drawing.Point(422, 151);
            this.txtToDate.Name = "txtToDate";
            this.txtToDate.Size = new System.Drawing.Size(154, 29);
            this.txtToDate.TabIndex = 49;
            // 
            // dtpToDate
            // 
            this.dtpToDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpToDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToDate.Location = new System.Drawing.Point(421, 150);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(186, 29);
            this.dtpToDate.TabIndex = 48;
            this.dtpToDate.ValueChanged += new System.EventHandler(this.dtpToDate_ValueChanged);
            // 
            // txtFromDate
            // 
            this.txtFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFromDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtFromDate.Location = new System.Drawing.Point(151, 152);
            this.txtFromDate.Name = "txtFromDate";
            this.txtFromDate.Size = new System.Drawing.Size(155, 29);
            this.txtFromDate.TabIndex = 47;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFromDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(150, 151);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(186, 29);
            this.dtpFromDate.TabIndex = 46;
            this.dtpFromDate.ValueChanged += new System.EventHandler(this.dtpFromDate_ValueChanged);
            // 
            // btnStartMigration
            // 
            this.btnStartMigration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStartMigration.BackColor = System.Drawing.Color.Purple;
            this.btnStartMigration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartMigration.FlatAppearance.BorderSize = 0;
            this.btnStartMigration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartMigration.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartMigration.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnStartMigration.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnStartMigration.IconColor = System.Drawing.Color.White;
            this.btnStartMigration.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnStartMigration.IconSize = 27;
            this.btnStartMigration.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnStartMigration.Location = new System.Drawing.Point(162, 228);
            this.btnStartMigration.Margin = new System.Windows.Forms.Padding(2);
            this.btnStartMigration.Name = "btnStartMigration";
            this.btnStartMigration.Size = new System.Drawing.Size(104, 40);
            this.btnStartMigration.TabIndex = 45;
            this.btnStartMigration.Text = "Start";
            this.btnStartMigration.UseVisualStyleBackColor = false;
            this.btnStartMigration.Click += new System.EventHandler(this.btnStartMigration_Click);
            // 
            // btnStopMigration
            // 
            this.btnStopMigration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStopMigration.BackColor = System.Drawing.Color.DarkGray;
            this.btnStopMigration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStopMigration.FlatAppearance.BorderSize = 0;
            this.btnStopMigration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopMigration.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStopMigration.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnStopMigration.IconChar = FontAwesome.Sharp.IconChar.StopCircle;
            this.btnStopMigration.IconColor = System.Drawing.Color.White;
            this.btnStopMigration.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnStopMigration.IconSize = 27;
            this.btnStopMigration.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnStopMigration.Location = new System.Drawing.Point(446, 228);
            this.btnStopMigration.Margin = new System.Windows.Forms.Padding(2);
            this.btnStopMigration.Name = "btnStopMigration";
            this.btnStopMigration.Size = new System.Drawing.Size(110, 40);
            this.btnStopMigration.TabIndex = 44;
            this.btnStopMigration.Text = "Stop ";
            this.btnStopMigration.UseVisualStyleBackColor = false;
            this.btnStopMigration.Click += new System.EventHandler(this.btnStopMigration_Click);
            // 
            // cmbTemplate
            // 
            this.cmbTemplate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTemplate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbTemplate.FormattingEnabled = true;
            this.cmbTemplate.Location = new System.Drawing.Point(422, 70);
            this.cmbTemplate.Name = "cmbTemplate";
            this.cmbTemplate.Size = new System.Drawing.Size(185, 29);
            this.cmbTemplate.TabIndex = 41;
            // 
            // lblTemplate
            // 
            this.lblTemplate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTemplate.ForeColor = System.Drawing.Color.Navy;
            this.lblTemplate.Location = new System.Drawing.Point(343, 72);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(79, 21);
            this.lblTemplate.TabIndex = 40;
            this.lblTemplate.Text = "Template :";
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTotalCount.Location = new System.Drawing.Point(442, 406);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(19, 21);
            this.lblTotalCount.TabIndex = 39;
            this.lblTotalCount.Text = "0";
            this.lblTotalCount.Visible = false;
            // 
            // lblDivide
            // 
            this.lblDivide.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDivide.AutoSize = true;
            this.lblDivide.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDivide.Location = new System.Drawing.Point(402, 406);
            this.lblDivide.Name = "lblDivide";
            this.lblDivide.Size = new System.Drawing.Size(16, 21);
            this.lblDivide.TabIndex = 38;
            this.lblDivide.Text = "/";
            this.lblDivide.Visible = false;
            // 
            // lblProcessingCount
            // 
            this.lblProcessingCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProcessingCount.AutoSize = true;
            this.lblProcessingCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblProcessingCount.Location = new System.Drawing.Point(352, 406);
            this.lblProcessingCount.Name = "lblProcessingCount";
            this.lblProcessingCount.Size = new System.Drawing.Size(19, 21);
            this.lblProcessingCount.TabIndex = 37;
            this.lblProcessingCount.Text = "0";
            this.lblProcessingCount.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCount.ForeColor = System.Drawing.Color.Navy;
            this.lblCount.Location = new System.Drawing.Point(206, 406);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(52, 21);
            this.lblCount.TabIndex = 36;
            this.lblCount.Text = "Count";
            this.lblCount.Visible = false;
            // 
            // pbLoading
            // 
            this.pbLoading.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbLoading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbLoading.Image = global::P8TOP8.Properties.Resources.loading_rect1_ezgif_com_crop__1_;
            this.pbLoading.Location = new System.Drawing.Point(338, 330);
            this.pbLoading.Name = "pbLoading";
            this.pbLoading.Size = new System.Drawing.Size(140, 27);
            this.pbLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbLoading.TabIndex = 35;
            this.pbLoading.TabStop = false;
            this.pbLoading.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblStatus.ForeColor = System.Drawing.Color.Navy;
            this.lblStatus.Location = new System.Drawing.Point(206, 331);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(52, 21);
            this.lblStatus.TabIndex = 34;
            this.lblStatus.Text = "Status";
            this.lblStatus.Visible = false;
            // 
            // lblToDate
            // 
            this.lblToDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblToDate.ForeColor = System.Drawing.Color.Navy;
            this.lblToDate.Location = new System.Drawing.Point(350, 152);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(68, 21);
            this.lblToDate.TabIndex = 31;
            this.lblToDate.Text = "To Date :";
            // 
            // lblFromDate
            // 
            this.lblFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFromDate.ForeColor = System.Drawing.Color.Navy;
            this.lblFromDate.Location = new System.Drawing.Point(57, 155);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(90, 21);
            this.lblFromDate.TabIndex = 30;
            this.lblFromDate.Text = "From Date :";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(19, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 21);
            this.label1.TabIndex = 27;
            this.label1.Text = "Document Class :";
            // 
            // cmbISDocumentClass
            // 
            this.cmbISDocumentClass.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbISDocumentClass.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbISDocumentClass.FormattingEnabled = true;
            this.cmbISDocumentClass.Location = new System.Drawing.Point(150, 72);
            this.cmbISDocumentClass.Name = "cmbISDocumentClass";
            this.cmbISDocumentClass.Size = new System.Drawing.Size(186, 29);
            this.cmbISDocumentClass.TabIndex = 26;
            // 
            // DataMigration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "DataMigration";
            this.Size = new System.Drawing.Size(1017, 719);
            this.Load += new System.EventHandler(this.DataMigration_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLoading)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbTemplate;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblDivide;
        private System.Windows.Forms.Label lblProcessingCount;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.PictureBox pbLoading;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbISDocumentClass;
        private System.Windows.Forms.Timer tmrGetRecords;
        private System.ComponentModel.BackgroundWorker bgMigration;
        private FontAwesome.Sharp.IconButton btnStartMigration;
        private FontAwesome.Sharp.IconButton btnStopMigration;
        private System.Windows.Forms.TextBox txtFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.TextBox txtToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
    }
}


