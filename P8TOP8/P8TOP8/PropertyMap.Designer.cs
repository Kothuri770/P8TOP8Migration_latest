namespace P8TOP8
{
    partial class PropertyMap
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvPropMapping = new System.Windows.Forms.DataGridView();
            this.grpbTemplatedtls = new System.Windows.Forms.GroupBox();
            this.cmbPropertyTemplate = new System.Windows.Forms.ComboBox();
            this.lblPropCount = new System.Windows.Forms.Label();
            this.lblPropertiesCount = new System.Windows.Forms.Label();
            this.lblSourceDocClass = new System.Windows.Forms.Label();
            this.cmbSourceDocClass = new System.Windows.Forms.ComboBox();
            this.lblTemplateName = new System.Windows.Forms.Label();
            this.lblDestinationDocClass = new System.Windows.Forms.Label();
            this.cmbDestinationDocClass = new System.Windows.Forms.ComboBox();
            this.btnSaveTemplate = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnMap = new System.Windows.Forms.Button();
            this.lblDestinationProperties = new System.Windows.Forms.Label();
            this.cmbFEMProperties = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropMapping)).BeginInit();
            this.grpbTemplatedtls.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPropMapping
            // 
            this.dgvPropMapping.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPropMapping.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPropMapping.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPropMapping.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPropMapping.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPropMapping.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPropMapping.GridColor = System.Drawing.SystemColors.Control;
            this.dgvPropMapping.Location = new System.Drawing.Point(215, 307);
            this.dgvPropMapping.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgvPropMapping.Name = "dgvPropMapping";
            this.dgvPropMapping.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPropMapping.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPropMapping.RowHeadersWidth = 51;
            this.dgvPropMapping.Size = new System.Drawing.Size(779, 353);
            this.dgvPropMapping.TabIndex = 0;
            this.dgvPropMapping.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPropMapping_CellClick);
            // 
            // grpbTemplatedtls
            // 
            this.grpbTemplatedtls.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpbTemplatedtls.Controls.Add(this.cmbPropertyTemplate);
            this.grpbTemplatedtls.Controls.Add(this.lblPropCount);
            this.grpbTemplatedtls.Controls.Add(this.lblPropertiesCount);
            this.grpbTemplatedtls.Controls.Add(this.lblSourceDocClass);
            this.grpbTemplatedtls.Controls.Add(this.cmbSourceDocClass);
            this.grpbTemplatedtls.Controls.Add(this.lblTemplateName);
            this.grpbTemplatedtls.Controls.Add(this.lblDestinationDocClass);
            this.grpbTemplatedtls.Controls.Add(this.cmbDestinationDocClass);
            this.grpbTemplatedtls.Controls.Add(this.btnSaveTemplate);
            this.grpbTemplatedtls.Controls.Add(this.btnRemove);
            this.grpbTemplatedtls.Controls.Add(this.btnMap);
            this.grpbTemplatedtls.Controls.Add(this.lblDestinationProperties);
            this.grpbTemplatedtls.Controls.Add(this.cmbFEMProperties);
            this.grpbTemplatedtls.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.grpbTemplatedtls.ForeColor = System.Drawing.Color.Navy;
            this.grpbTemplatedtls.Location = new System.Drawing.Point(215, 57);
            this.grpbTemplatedtls.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grpbTemplatedtls.Name = "grpbTemplatedtls";
            this.grpbTemplatedtls.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.grpbTemplatedtls.Size = new System.Drawing.Size(779, 253);
            this.grpbTemplatedtls.TabIndex = 37;
            this.grpbTemplatedtls.TabStop = false;
            // 
            // cmbPropertyTemplate
            // 
            this.cmbPropertyTemplate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPropertyTemplate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbPropertyTemplate.FormattingEnabled = true;
            this.cmbPropertyTemplate.Location = new System.Drawing.Point(214, 44);
            this.cmbPropertyTemplate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbPropertyTemplate.Name = "cmbPropertyTemplate";
            this.cmbPropertyTemplate.Size = new System.Drawing.Size(170, 29);
            this.cmbPropertyTemplate.TabIndex = 114;
            this.cmbPropertyTemplate.SelectedIndexChanged += new System.EventHandler(this.cmbPropertyTemplate_SelectedIndexChanged);
            // 
            // lblPropCount
            // 
            this.lblPropCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPropCount.AutoSize = true;
            this.lblPropCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPropCount.Location = new System.Drawing.Point(231, 172);
            this.lblPropCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPropCount.Name = "lblPropCount";
            this.lblPropCount.Size = new System.Drawing.Size(0, 21);
            this.lblPropCount.TabIndex = 113;
            this.lblPropCount.Visible = false;
            // 
            // lblPropertiesCount
            // 
            this.lblPropertiesCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPropertiesCount.AutoSize = true;
            this.lblPropertiesCount.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPropertiesCount.ForeColor = System.Drawing.Color.Navy;
            this.lblPropertiesCount.Location = new System.Drawing.Point(77, 166);
            this.lblPropertiesCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPropertiesCount.Name = "lblPropertiesCount";
            this.lblPropertiesCount.Size = new System.Drawing.Size(102, 15);
            this.lblPropertiesCount.TabIndex = 112;
            this.lblPropertiesCount.Text = "Properties Count :";
            this.lblPropertiesCount.Visible = false;
            // 
            // lblSourceDocClass
            // 
            this.lblSourceDocClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSourceDocClass.AutoSize = true;
            this.lblSourceDocClass.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceDocClass.ForeColor = System.Drawing.Color.Navy;
            this.lblSourceDocClass.Location = new System.Drawing.Point(428, 46);
            this.lblSourceDocClass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSourceDocClass.Name = "lblSourceDocClass";
            this.lblSourceDocClass.Size = new System.Drawing.Size(138, 15);
            this.lblSourceDocClass.TabIndex = 110;
            this.lblSourceDocClass.Text = "Source Document Class :";
            // 
            // cmbSourceDocClass
            // 
            this.cmbSourceDocClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSourceDocClass.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbSourceDocClass.FormattingEnabled = true;
            this.cmbSourceDocClass.Location = new System.Drawing.Point(609, 43);
            this.cmbSourceDocClass.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cmbSourceDocClass.Name = "cmbSourceDocClass";
            this.cmbSourceDocClass.Size = new System.Drawing.Size(160, 29);
            this.cmbSourceDocClass.TabIndex = 111;
            this.cmbSourceDocClass.SelectedIndexChanged += new System.EventHandler(this.cmbSourceDocClass_SelectedIndexChanged);
            // 
            // lblTemplateName
            // 
            this.lblTemplateName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTemplateName.AutoSize = true;
            this.lblTemplateName.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemplateName.ForeColor = System.Drawing.Color.Navy;
            this.lblTemplateName.Location = new System.Drawing.Point(84, 47);
            this.lblTemplateName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTemplateName.Name = "lblTemplateName";
            this.lblTemplateName.Size = new System.Drawing.Size(97, 15);
            this.lblTemplateName.TabIndex = 109;
            this.lblTemplateName.Text = "Template Name :";
            // 
            // lblDestinationDocClass
            // 
            this.lblDestinationDocClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDestinationDocClass.AutoSize = true;
            this.lblDestinationDocClass.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestinationDocClass.ForeColor = System.Drawing.Color.Navy;
            this.lblDestinationDocClass.Location = new System.Drawing.Point(4, 113);
            this.lblDestinationDocClass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDestinationDocClass.Name = "lblDestinationDocClass";
            this.lblDestinationDocClass.Size = new System.Drawing.Size(162, 15);
            this.lblDestinationDocClass.TabIndex = 108;
            this.lblDestinationDocClass.Text = "Destination Document Class :";
            // 
            // cmbDestinationDocClass
            // 
            this.cmbDestinationDocClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDestinationDocClass.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbDestinationDocClass.FormattingEnabled = true;
            this.cmbDestinationDocClass.Location = new System.Drawing.Point(214, 108);
            this.cmbDestinationDocClass.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cmbDestinationDocClass.Name = "cmbDestinationDocClass";
            this.cmbDestinationDocClass.Size = new System.Drawing.Size(170, 29);
            this.cmbDestinationDocClass.TabIndex = 107;
            this.cmbDestinationDocClass.SelectedIndexChanged += new System.EventHandler(this.cmbDestinationDocClass_SelectedIndexChanged);
            // 
            // btnSaveTemplate
            // 
            this.btnSaveTemplate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveTemplate.BackColor = System.Drawing.Color.Purple;
            this.btnSaveTemplate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveTemplate.FlatAppearance.BorderSize = 0;
            this.btnSaveTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveTemplate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnSaveTemplate.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnSaveTemplate.Location = new System.Drawing.Point(609, 182);
            this.btnSaveTemplate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSaveTemplate.Name = "btnSaveTemplate";
            this.btnSaveTemplate.Size = new System.Drawing.Size(120, 39);
            this.btnSaveTemplate.TabIndex = 105;
            this.btnSaveTemplate.Text = "Save To XML";
            this.btnSaveTemplate.UseVisualStyleBackColor = false;
            this.btnSaveTemplate.Click += new System.EventHandler(this.btnSaveTemplate_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemove.BackColor = System.Drawing.Color.Purple;
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnRemove.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnRemove.Location = new System.Drawing.Point(426, 183);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(96, 39);
            this.btnRemove.TabIndex = 104;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnMap
            // 
            this.btnMap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMap.BackColor = System.Drawing.Color.Purple;
            this.btnMap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMap.Enabled = false;
            this.btnMap.FlatAppearance.BorderSize = 0;
            this.btnMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMap.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnMap.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnMap.Location = new System.Drawing.Point(290, 182);
            this.btnMap.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnMap.Name = "btnMap";
            this.btnMap.Size = new System.Drawing.Size(92, 42);
            this.btnMap.TabIndex = 103;
            this.btnMap.Text = "Map";
            this.btnMap.UseVisualStyleBackColor = false;
            this.btnMap.Visible = false;
            this.btnMap.Click += new System.EventHandler(this.btnMap_Click);
            // 
            // lblDestinationProperties
            // 
            this.lblDestinationProperties.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDestinationProperties.AutoSize = true;
            this.lblDestinationProperties.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestinationProperties.ForeColor = System.Drawing.Color.Navy;
            this.lblDestinationProperties.Location = new System.Drawing.Point(438, 112);
            this.lblDestinationProperties.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDestinationProperties.Name = "lblDestinationProperties";
            this.lblDestinationProperties.Size = new System.Drawing.Size(129, 15);
            this.lblDestinationProperties.TabIndex = 102;
            this.lblDestinationProperties.Text = "Destination Properties :";
            // 
            // cmbFEMProperties
            // 
            this.cmbFEMProperties.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFEMProperties.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbFEMProperties.FormattingEnabled = true;
            this.cmbFEMProperties.Location = new System.Drawing.Point(609, 108);
            this.cmbFEMProperties.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cmbFEMProperties.Name = "cmbFEMProperties";
            this.cmbFEMProperties.Size = new System.Drawing.Size(160, 29);
            this.cmbFEMProperties.TabIndex = 101;
            // 
            // PropertyMap
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grpbTemplatedtls);
            this.Controls.Add(this.dgvPropMapping);
            this.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "PropertyMap";
            this.Size = new System.Drawing.Size(1017, 685);
            this.Load += new System.EventHandler(this.PropertyMap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPropMapping)).EndInit();
            this.grpbTemplatedtls.ResumeLayout(false);
            this.grpbTemplatedtls.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPropMapping;
        private System.Windows.Forms.GroupBox grpbTemplatedtls;
        private System.Windows.Forms.Label lblPropertiesCount;
        private System.Windows.Forms.Label lblSourceDocClass;
        private System.Windows.Forms.ComboBox cmbSourceDocClass;
        private System.Windows.Forms.Label lblTemplateName;
        private System.Windows.Forms.Label lblDestinationDocClass;
        private System.Windows.Forms.ComboBox cmbDestinationDocClass;
        private System.Windows.Forms.Button btnSaveTemplate;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnMap;
        private System.Windows.Forms.Label lblDestinationProperties;
        private System.Windows.Forms.ComboBox cmbFEMProperties;
        private System.Windows.Forms.Label lblPropCount;
        private System.Windows.Forms.ComboBox cmbPropertyTemplate;

    }
}
