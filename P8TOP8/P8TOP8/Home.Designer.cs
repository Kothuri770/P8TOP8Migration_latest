namespace P8TOP8
{
    partial class Home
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            this.pnlUserControls = new System.Windows.Forms.Panel();
            this.listpanl = new System.Windows.Forms.Panel();
            this.pbDbMigration = new System.Windows.Forms.Button();
            this.pbReports = new System.Windows.Forms.Button();
            this.pbDataMigration = new System.Windows.Forms.Button();
            this.lblhd = new System.Windows.Forms.Label();
            this.pbDataExtraction = new System.Windows.Forms.Button();
            this.pbPropertyMapping = new System.Windows.Forms.Button();
            this.pbConfigurations = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.listbutn = new FontAwesome.Sharp.IconButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.toppanel = new System.Windows.Forms.Panel();
            this.hedlbl = new System.Windows.Forms.Label();
            this.minbtn = new FontAwesome.Sharp.IconButton();
            this.closbtn = new FontAwesome.Sharp.IconButton();
            this.listpanl.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.toppanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUserControls
            // 
            this.pnlUserControls.BackColor = System.Drawing.Color.White;
            this.pnlUserControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUserControls.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlUserControls.Location = new System.Drawing.Point(0, 0);
            this.pnlUserControls.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlUserControls.Name = "pnlUserControls";
            this.pnlUserControls.Size = new System.Drawing.Size(1010, 679);
            this.pnlUserControls.TabIndex = 0;
            // 
            // listpanl
            // 
            this.listpanl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.listpanl.Controls.Add(this.pbDbMigration);
            this.listpanl.Controls.Add(this.pbReports);
            this.listpanl.Controls.Add(this.pbDataMigration);
            this.listpanl.Controls.Add(this.lblhd);
            this.listpanl.Controls.Add(this.pbDataExtraction);
            this.listpanl.Controls.Add(this.pbPropertyMapping);
            this.listpanl.Controls.Add(this.pbConfigurations);
            this.listpanl.Controls.Add(this.panel4);
            this.listpanl.Dock = System.Windows.Forms.DockStyle.Left;
            this.listpanl.Location = new System.Drawing.Point(0, 0);
            this.listpanl.Margin = new System.Windows.Forms.Padding(2);
            this.listpanl.Name = "listpanl";
            this.listpanl.Size = new System.Drawing.Size(198, 679);
            this.listpanl.TabIndex = 9;
            // 
            // pbDbMigration
            // 
            this.pbDbMigration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pbDbMigration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbDbMigration.FlatAppearance.BorderSize = 0;
            this.pbDbMigration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pbDbMigration.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pbDbMigration.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbDbMigration.Image = global::P8TOP8.Properties.Resources.uplod;
            this.pbDbMigration.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pbDbMigration.Location = new System.Drawing.Point(0, 612);
            this.pbDbMigration.Margin = new System.Windows.Forms.Padding(2);
            this.pbDbMigration.Name = "pbDbMigration";
            this.pbDbMigration.Size = new System.Drawing.Size(198, 52);
            this.pbDbMigration.TabIndex = 11;
            this.pbDbMigration.Tag = "   DB";
            this.pbDbMigration.Text = "     DB";
            this.pbDbMigration.UseVisualStyleBackColor = false;
            this.pbDbMigration.Click += new System.EventHandler(this.pbDbMigration_Click);
            // 
            // pbReports
            // 
            this.pbReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pbReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbReports.FlatAppearance.BorderSize = 0;
            this.pbReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pbReports.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pbReports.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbReports.Image = global::P8TOP8.Properties.Resources.clipboard__3_;
            this.pbReports.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pbReports.Location = new System.Drawing.Point(0, 519);
            this.pbReports.Margin = new System.Windows.Forms.Padding(2);
            this.pbReports.Name = "pbReports";
            this.pbReports.Size = new System.Drawing.Size(198, 52);
            this.pbReports.TabIndex = 10;
            this.pbReports.Tag = "Reconciliation";
            this.pbReports.Text = "Reconciliation";
            this.pbReports.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.pbReports.UseVisualStyleBackColor = false;
            this.pbReports.Click += new System.EventHandler(this.pbReports_Click);
            // 
            // pbDataMigration
            // 
            this.pbDataMigration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pbDataMigration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbDataMigration.FlatAppearance.BorderSize = 0;
            this.pbDataMigration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pbDataMigration.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pbDataMigration.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbDataMigration.Image = global::P8TOP8.Properties.Resources._001_import;
            this.pbDataMigration.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pbDataMigration.Location = new System.Drawing.Point(0, 427);
            this.pbDataMigration.Margin = new System.Windows.Forms.Padding(2);
            this.pbDataMigration.Name = "pbDataMigration";
            this.pbDataMigration.Size = new System.Drawing.Size(198, 52);
            this.pbDataMigration.TabIndex = 9;
            this.pbDataMigration.Tag = "  Import";
            this.pbDataMigration.Text = "   Import";
            this.pbDataMigration.UseVisualStyleBackColor = false;
            this.pbDataMigration.Click += new System.EventHandler(this.pbDataMigration_Click);
            // 
            // lblhd
            // 
            this.lblhd.AutoSize = true;
            this.lblhd.BackColor = System.Drawing.Color.Transparent;
            this.lblhd.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblhd.Location = new System.Drawing.Point(63, 77);
            this.lblhd.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblhd.Name = "lblhd";
            this.lblhd.Size = new System.Drawing.Size(114, 29);
            this.lblhd.TabIndex = 4;
            this.lblhd.Text = "Alchemy";
            // 
            // pbDataExtraction
            // 
            this.pbDataExtraction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pbDataExtraction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbDataExtraction.Enabled = false;
            this.pbDataExtraction.FlatAppearance.BorderSize = 0;
            this.pbDataExtraction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pbDataExtraction.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pbDataExtraction.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbDataExtraction.Image = global::P8TOP8.Properties.Resources.share;
            this.pbDataExtraction.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pbDataExtraction.Location = new System.Drawing.Point(0, 335);
            this.pbDataExtraction.Margin = new System.Windows.Forms.Padding(2);
            this.pbDataExtraction.Name = "pbDataExtraction";
            this.pbDataExtraction.Size = new System.Drawing.Size(198, 52);
            this.pbDataExtraction.TabIndex = 8;
            this.pbDataExtraction.Tag = "    Extraction";
            this.pbDataExtraction.Text = "       Extraction";
            this.pbDataExtraction.UseVisualStyleBackColor = false;
            this.pbDataExtraction.Click += new System.EventHandler(this.pbDataExtraction_Click);
            // 
            // pbPropertyMapping
            // 
            this.pbPropertyMapping.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pbPropertyMapping.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbPropertyMapping.FlatAppearance.BorderSize = 0;
            this.pbPropertyMapping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pbPropertyMapping.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pbPropertyMapping.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbPropertyMapping.Image = global::P8TOP8.Properties.Resources.neural_network__4_;
            this.pbPropertyMapping.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pbPropertyMapping.Location = new System.Drawing.Point(0, 242);
            this.pbPropertyMapping.Margin = new System.Windows.Forms.Padding(2);
            this.pbPropertyMapping.Name = "pbPropertyMapping";
            this.pbPropertyMapping.Size = new System.Drawing.Size(198, 52);
            this.pbPropertyMapping.TabIndex = 7;
            this.pbPropertyMapping.Tag = "   Mapping";
            this.pbPropertyMapping.Text = "      Mapping";
            this.pbPropertyMapping.UseVisualStyleBackColor = false;
            this.pbPropertyMapping.Click += new System.EventHandler(this.pbPropertyMapping_Click);
            // 
            // pbConfigurations
            // 
            this.pbConfigurations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pbConfigurations.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbConfigurations.FlatAppearance.BorderSize = 0;
            this.pbConfigurations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pbConfigurations.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pbConfigurations.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.pbConfigurations.Image = global::P8TOP8.Properties.Resources.software_engineer__3_;
            this.pbConfigurations.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pbConfigurations.Location = new System.Drawing.Point(0, 150);
            this.pbConfigurations.Margin = new System.Windows.Forms.Padding(2);
            this.pbConfigurations.Name = "pbConfigurations";
            this.pbConfigurations.Size = new System.Drawing.Size(198, 52);
            this.pbConfigurations.TabIndex = 6;
            this.pbConfigurations.Tag = "   Settings";
            this.pbConfigurations.Text = "     Settings";
            this.pbConfigurations.UseVisualStyleBackColor = false;
            this.pbConfigurations.Click += new System.EventHandler(this.pbConfigurations_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.listbutn);
            this.panel4.Controls.Add(this.pictureBox1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(198, 88);
            this.panel4.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(117, 92);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "Migration";
            // 
            // listbutn
            // 
            this.listbutn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.listbutn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.listbutn.FlatAppearance.BorderSize = 0;
            this.listbutn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.listbutn.IconChar = FontAwesome.Sharp.IconChar.List;
            this.listbutn.IconColor = System.Drawing.Color.White;
            this.listbutn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.listbutn.Location = new System.Drawing.Point(149, 2);
            this.listbutn.Margin = new System.Windows.Forms.Padding(2);
            this.listbutn.Name = "listbutn";
            this.listbutn.Size = new System.Drawing.Size(47, 55);
            this.listbutn.TabIndex = 0;
            this.listbutn.UseVisualStyleBackColor = false;
            this.listbutn.Click += new System.EventHandler(this.listbutn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::P8TOP8.Properties.Resources.Logo_im;
            this.pictureBox1.Location = new System.Drawing.Point(0, -1);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(198, 112);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // toppanel
            // 
            this.toppanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.toppanel.Controls.Add(this.hedlbl);
            this.toppanel.Controls.Add(this.minbtn);
            this.toppanel.Controls.Add(this.closbtn);
            this.toppanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toppanel.Location = new System.Drawing.Point(198, 0);
            this.toppanel.Margin = new System.Windows.Forms.Padding(2);
            this.toppanel.Name = "toppanel";
            this.toppanel.Size = new System.Drawing.Size(812, 36);
            this.toppanel.TabIndex = 10;
            this.toppanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.toppanel_MouseDown);
            // 
            // hedlbl
            // 
            this.hedlbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.hedlbl.AutoSize = true;
            this.hedlbl.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hedlbl.Location = new System.Drawing.Point(286, 1);
            this.hedlbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.hedlbl.Name = "hedlbl";
            this.hedlbl.Size = new System.Drawing.Size(0, 23);
            this.hedlbl.TabIndex = 3;
            this.hedlbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // minbtn
            // 
            this.minbtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.minbtn.BackColor = System.Drawing.Color.Transparent;
            this.minbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.minbtn.FlatAppearance.BorderSize = 0;
            this.minbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minbtn.IconChar = FontAwesome.Sharp.IconChar.WindowMinimize;
            this.minbtn.IconColor = System.Drawing.Color.White;
            this.minbtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.minbtn.IconSize = 30;
            this.minbtn.Location = new System.Drawing.Point(718, -1);
            this.minbtn.Margin = new System.Windows.Forms.Padding(2);
            this.minbtn.Name = "minbtn";
            this.minbtn.Size = new System.Drawing.Size(40, 40);
            this.minbtn.TabIndex = 2;
            this.minbtn.UseVisualStyleBackColor = false;
            this.minbtn.Click += new System.EventHandler(this.minbtn_Click);
            // 
            // closbtn
            // 
            this.closbtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.closbtn.BackColor = System.Drawing.Color.Red;
            this.closbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closbtn.FlatAppearance.BorderSize = 0;
            this.closbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.closbtn.IconChar = FontAwesome.Sharp.IconChar.X;
            this.closbtn.IconColor = System.Drawing.Color.White;
            this.closbtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.closbtn.IconSize = 30;
            this.closbtn.Location = new System.Drawing.Point(753, 1);
            this.closbtn.Margin = new System.Windows.Forms.Padding(2);
            this.closbtn.Name = "closbtn";
            this.closbtn.Size = new System.Drawing.Size(35, 38);
            this.closbtn.TabIndex = 0;
            this.closbtn.UseVisualStyleBackColor = false;
            this.closbtn.Click += new System.EventHandler(this.closbtn_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1010, 679);
            this.Controls.Add(this.toppanel);
            this.Controls.Add(this.listpanl);
            this.Controls.Add(this.pnlUserControls);
            this.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Home_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Home_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Home_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Home_MouseUp);
            this.listpanl.ResumeLayout(false);
            this.listpanl.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.toppanel.ResumeLayout(false);
            this.toppanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUserControls;
        private System.Windows.Forms.Panel listpanl;
        private System.Windows.Forms.Button pbDbMigration;
        private System.Windows.Forms.Button pbReports;
        private System.Windows.Forms.Button pbDataMigration;
        private System.Windows.Forms.Button pbDataExtraction;
        private System.Windows.Forms.Button pbPropertyMapping;
        private System.Windows.Forms.Button pbConfigurations;
        private System.Windows.Forms.Panel panel4;
        private FontAwesome.Sharp.IconButton listbutn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel toppanel;
        private System.Windows.Forms.Label hedlbl;
        private FontAwesome.Sharp.IconButton minbtn;
        private FontAwesome.Sharp.IconButton closbtn;
        private System.Windows.Forms.Label lblhd;
        private System.Windows.Forms.Label label1;
    }
}
