namespace P8TOP8
{
    partial class DataExtraction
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
            this.bgExtraction = new System.ComponentModel.BackgroundWorker();
            this.tmrExtract = new System.Windows.Forms.Timer(this.components);
            this.grpbDataExtraction = new System.Windows.Forms.GroupBox();
            this.btnContentCopy = new FontAwesome.Sharp.IconButton();
            this.btnStopExtract = new FontAwesome.Sharp.IconButton();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblDivide = new System.Windows.Forms.Label();
            this.lblProcessingCount = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtToDate = new System.Windows.Forms.TextBox();
            this.txtFromDate = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pbLoading = new System.Windows.Forms.PictureBox();
            this.cmbDocumentClass = new System.Windows.Forms.ComboBox();
            this.lblSelectJob = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.grpbDataExtraction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLoading)).BeginInit();
            this.SuspendLayout();
            // 
            // bgExtraction
            // 
            this.bgExtraction.WorkerSupportsCancellation = true;
            this.bgExtraction.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgExtraction_DoWork);
            // 
            // tmrExtract
            // 
            this.tmrExtract.Tick += new System.EventHandler(this.tmrExtract_Tick);
            // 
            // grpbDataExtraction
            // 
            this.grpbDataExtraction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpbDataExtraction.Controls.Add(this.btnContentCopy);
            this.grpbDataExtraction.Controls.Add(this.btnStopExtract);
            this.grpbDataExtraction.Controls.Add(this.lblTotalCount);
            this.grpbDataExtraction.Controls.Add(this.lblDivide);
            this.grpbDataExtraction.Controls.Add(this.lblProcessingCount);
            this.grpbDataExtraction.Controls.Add(this.lblCount);
            this.grpbDataExtraction.Controls.Add(this.txtToDate);
            this.grpbDataExtraction.Controls.Add(this.txtFromDate);
            this.grpbDataExtraction.Controls.Add(this.lblStatus);
            this.grpbDataExtraction.Controls.Add(this.pbLoading);
            this.grpbDataExtraction.Controls.Add(this.cmbDocumentClass);
            this.grpbDataExtraction.Controls.Add(this.lblSelectJob);
            this.grpbDataExtraction.Controls.Add(this.dtpToDate);
            this.grpbDataExtraction.Controls.Add(this.lblToDate);
            this.grpbDataExtraction.Controls.Add(this.lblFromDate);
            this.grpbDataExtraction.Controls.Add(this.dtpFromDate);
            this.grpbDataExtraction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grpbDataExtraction.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbDataExtraction.Location = new System.Drawing.Point(149, 44);
            this.grpbDataExtraction.Name = "grpbDataExtraction";
            this.grpbDataExtraction.Size = new System.Drawing.Size(649, 527);
            this.grpbDataExtraction.TabIndex = 7;
            this.grpbDataExtraction.TabStop = false;
            // 
            // btnContentCopy
            // 
            this.btnContentCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnContentCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnContentCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContentCopy.FlatAppearance.BorderSize = 0;
            this.btnContentCopy.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContentCopy.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnContentCopy.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.btnContentCopy.IconColor = System.Drawing.Color.White;
            this.btnContentCopy.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnContentCopy.IconSize = 27;
            this.btnContentCopy.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnContentCopy.Location = new System.Drawing.Point(163, 226);
            this.btnContentCopy.Margin = new System.Windows.Forms.Padding(2);
            this.btnContentCopy.Name = "btnContentCopy";
            this.btnContentCopy.Size = new System.Drawing.Size(107, 40);
            this.btnContentCopy.TabIndex = 45;
            this.btnContentCopy.Text = "Start";
            this.btnContentCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContentCopy.FlatAppearance.BorderSize = 0;
            this.btnContentCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnContentCopy.UseVisualStyleBackColor = false;
            this.btnContentCopy.Click += new System.EventHandler(this.btnContentCopy_Click);
            // 
            // btnStopExtract
            // 
            this.btnStopExtract.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStopExtract.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(52)))), ((int)(((byte)(56)))));
            this.btnStopExtract.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopExtract.FlatAppearance.BorderSize = 0;
            this.btnStopExtract.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStopExtract.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnStopExtract.IconChar = FontAwesome.Sharp.IconChar.StopCircle;
            this.btnStopExtract.IconColor = System.Drawing.Color.White;
            this.btnStopExtract.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnStopExtract.IconSize = 27;
            this.btnStopExtract.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnStopExtract.Location = new System.Drawing.Point(396, 226);
            this.btnStopExtract.Margin = new System.Windows.Forms.Padding(2);
            this.btnStopExtract.Name = "btnStopExtract";
            this.btnStopExtract.Size = new System.Drawing.Size(101, 40);
            this.btnStopExtract.TabIndex = 44;
            this.btnStopExtract.Text = "Stop ";
            this.btnStopExtract.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopExtract.FlatAppearance.BorderSize = 0;
            this.btnStopExtract.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStopExtract.UseVisualStyleBackColor = false;
            this.btnStopExtract.Click += new System.EventHandler(this.btnStopExtract_Click);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCount.Location = new System.Drawing.Point(436, 377);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(19, 21);
            this.lblTotalCount.TabIndex = 43;
            this.lblTotalCount.Text = "0";
            this.lblTotalCount.Visible = false;
            // 
            // lblDivide
            // 
            this.lblDivide.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDivide.AutoSize = true;
            this.lblDivide.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDivide.Location = new System.Drawing.Point(392, 377);
            this.lblDivide.Name = "lblDivide";
            this.lblDivide.Size = new System.Drawing.Size(16, 21);
            this.lblDivide.TabIndex = 42;
            this.lblDivide.Text = "/";
            this.lblDivide.Visible = false;
            // 
            // lblProcessingCount
            // 
            this.lblProcessingCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProcessingCount.AutoSize = true;
            this.lblProcessingCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProcessingCount.Location = new System.Drawing.Point(341, 377);
            this.lblProcessingCount.Name = "lblProcessingCount";
            this.lblProcessingCount.Size = new System.Drawing.Size(19, 21);
            this.lblProcessingCount.TabIndex = 41;
            this.lblProcessingCount.Text = "0";
            this.lblProcessingCount.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblCount.Location = new System.Drawing.Point(198, 377);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(52, 21);
            this.lblCount.TabIndex = 40;
            this.lblCount.Text = "Count";
            this.lblCount.Visible = false;
            // 
            // txtToDate
            // 
            this.txtToDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtToDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToDate.Location = new System.Drawing.Point(277, 159);
            this.txtToDate.Name = "txtToDate";
            this.txtToDate.Size = new System.Drawing.Size(154, 29);
            this.txtToDate.TabIndex = 21;
            // 
            // txtFromDate
            // 
            this.txtFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFromDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFromDate.Location = new System.Drawing.Point(278, 99);
            this.txtFromDate.Name = "txtFromDate";
            this.txtFromDate.Size = new System.Drawing.Size(155, 29);
            this.txtFromDate.TabIndex = 20;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblStatus.Location = new System.Drawing.Point(198, 307);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(52, 21);
            this.lblStatus.TabIndex = 19;
            this.lblStatus.Text = "Status";
            this.lblStatus.Visible = false;
            // 
            // pbLoading
            // 
            this.pbLoading.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pbLoading.Image = global::P8TOP8.Properties.Resources.loading_rect1_ezgif_com_crop__1_;
            this.pbLoading.Location = new System.Drawing.Point(331, 307);
            this.pbLoading.Margin = new System.Windows.Forms.Padding(0);
            this.pbLoading.Name = "pbLoading";
            this.pbLoading.Size = new System.Drawing.Size(138, 25);
            this.pbLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pbLoading.TabIndex = 18;
            this.pbLoading.TabStop = false;
            this.pbLoading.Visible = false;
            // 
            // cmbDocumentClass
            // 
            this.cmbDocumentClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDocumentClass.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDocumentClass.FormattingEnabled = true;
            this.cmbDocumentClass.Location = new System.Drawing.Point(276, 44);
            this.cmbDocumentClass.Name = "cmbDocumentClass";
            this.cmbDocumentClass.Size = new System.Drawing.Size(186, 29);
            this.cmbDocumentClass.TabIndex = 17;
            // 
            // lblSelectJob
            // 
            this.lblSelectJob.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSelectJob.AutoSize = true;
            this.lblSelectJob.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectJob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblSelectJob.Location = new System.Drawing.Point(121, 44);
            this.lblSelectJob.Name = "lblSelectJob";
            this.lblSelectJob.Size = new System.Drawing.Size(129, 21);
            this.lblSelectJob.TabIndex = 16;
            this.lblSelectJob.Text = "Document Class :";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpToDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToDate.Location = new System.Drawing.Point(276, 158);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(186, 29);
            this.dtpToDate.TabIndex = 15;
            this.dtpToDate.ValueChanged += new System.EventHandler(this.dtpToDate_ValueChanged);
            // 
            // lblToDate
            // 
            this.lblToDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblToDate.Location = new System.Drawing.Point(181, 157);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(68, 21);
            this.lblToDate.TabIndex = 14;
            this.lblToDate.Text = "To Date :";
            // 
            // lblFromDate
            // 
            this.lblFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblFromDate.Location = new System.Drawing.Point(159, 98);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(90, 21);
            this.lblFromDate.TabIndex = 13;
            this.lblFromDate.Text = "From Date :";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFromDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(277, 98);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(186, 29);
            this.dtpFromDate.TabIndex = 12;
            this.dtpFromDate.ValueChanged += new System.EventHandler(this.dtpFromDate_ValueChanged);
            // 
            // DataExtraction
            // 
            this.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grpbDataExtraction);
            this.Name = "DataExtraction";
            this.Size = new System.Drawing.Size(1017, 719);
            this.Load += new System.EventHandler(this.DataExtraction_Load);
            this.grpbDataExtraction.ResumeLayout(false);
            this.grpbDataExtraction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLoading)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbDataExtraction;
        private System.Windows.Forms.TextBox txtToDate;
        private System.Windows.Forms.TextBox txtFromDate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.PictureBox pbLoading;
        private System.Windows.Forms.ComboBox cmbDocumentClass;
        private System.Windows.Forms.Label lblSelectJob;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblDivide;
        private System.Windows.Forms.Label lblProcessingCount;
        private System.Windows.Forms.Label lblCount;
        private System.ComponentModel.BackgroundWorker bgExtraction;
        private System.Windows.Forms.Timer tmrExtract;
        private FontAwesome.Sharp.IconButton btnContentCopy;
        private FontAwesome.Sharp.IconButton btnStopExtract;
    }
}


