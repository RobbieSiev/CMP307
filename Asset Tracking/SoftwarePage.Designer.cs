namespace Asset_Tracking
{
    partial class SoftwarePage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.SoftwarePageTab = new System.Windows.Forms.TabControl();
            this.AddSoftware = new System.Windows.Forms.TabPage();
            this.hardwareListBox = new System.Windows.Forms.CheckedListBox();
            this.label10 = new System.Windows.Forms.Label();
            this.osInput = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.versionInput = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.manufacturerInput = new System.Windows.Forms.TextBox();
            this.employeePickerLabel = new System.Windows.Forms.Label();
            this.nameOfItemLabel = new System.Windows.Forms.Label();
            this.assetNameInput = new System.Windows.Forms.TextBox();
            this.addSoftwareButton = new System.Windows.Forms.Button();
            this.displayName = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Manufacturer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Version = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OperatingSystem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deleteAsset = new System.Windows.Forms.TabPage();
            this.deleteSoftwareComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.SoftwarePageTab.SuspendLayout();
            this.AddSoftware.SuspendLayout();
            this.displayName.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.deleteAsset.SuspendLayout();
            this.SuspendLayout();
            // 
            // SoftwarePageTab
            // 
            this.SoftwarePageTab.Controls.Add(this.AddSoftware);
            this.SoftwarePageTab.Controls.Add(this.displayName);
            this.SoftwarePageTab.Controls.Add(this.deleteAsset);
            this.SoftwarePageTab.Location = new System.Drawing.Point(6, 15);
            this.SoftwarePageTab.Margin = new System.Windows.Forms.Padding(4);
            this.SoftwarePageTab.Name = "SoftwarePageTab";
            this.SoftwarePageTab.SelectedIndex = 0;
            this.SoftwarePageTab.Size = new System.Drawing.Size(1428, 770);
            this.SoftwarePageTab.TabIndex = 1;
            this.SoftwarePageTab.SelectedIndexChanged += new System.EventHandler(this.SoftwarePageTab_SelectedIndexChanged);
            // 
            // AddSoftware
            // 
            this.AddSoftware.Controls.Add(this.hardwareListBox);
            this.AddSoftware.Controls.Add(this.label10);
            this.AddSoftware.Controls.Add(this.osInput);
            this.AddSoftware.Controls.Add(this.label8);
            this.AddSoftware.Controls.Add(this.versionInput);
            this.AddSoftware.Controls.Add(this.label7);
            this.AddSoftware.Controls.Add(this.manufacturerInput);
            this.AddSoftware.Controls.Add(this.employeePickerLabel);
            this.AddSoftware.Controls.Add(this.nameOfItemLabel);
            this.AddSoftware.Controls.Add(this.assetNameInput);
            this.AddSoftware.Controls.Add(this.addSoftwareButton);
            this.AddSoftware.Location = new System.Drawing.Point(8, 39);
            this.AddSoftware.Margin = new System.Windows.Forms.Padding(4);
            this.AddSoftware.Name = "AddSoftware";
            this.AddSoftware.Padding = new System.Windows.Forms.Padding(4);
            this.AddSoftware.Size = new System.Drawing.Size(1412, 723);
            this.AddSoftware.TabIndex = 0;
            this.AddSoftware.Text = "Add Software";
            this.AddSoftware.UseVisualStyleBackColor = true;
            this.AddSoftware.Click += new System.EventHandler(this.AddSoftware_Click);
            // 
            // hardwareListBox
            // 
            this.hardwareListBox.FormattingEnabled = true;
            this.hardwareListBox.Location = new System.Drawing.Point(527, 435);
            this.hardwareListBox.Margin = new System.Windows.Forms.Padding(6);
            this.hardwareListBox.Name = "hardwareListBox";
            this.hardwareListBox.Size = new System.Drawing.Size(236, 172);
            this.hardwareListBox.TabIndex = 21;
            this.hardwareListBox.SelectedIndexChanged += new System.EventHandler(this.hardwareListBox_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(491, 279);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(272, 37);
            this.label10.TabIndex = 20;
            this.label10.Text = "Operating System";
            // 
            // osInput
            // 
            this.osInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.osInput.Location = new System.Drawing.Point(511, 322);
            this.osInput.Margin = new System.Windows.Forms.Padding(4);
            this.osInput.Name = "osInput";
            this.osInput.Size = new System.Drawing.Size(252, 37);
            this.osInput.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(575, 196);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(126, 37);
            this.label8.TabIndex = 16;
            this.label8.Text = "Version";
            // 
            // versionInput
            // 
            this.versionInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.versionInput.Location = new System.Drawing.Point(511, 237);
            this.versionInput.Margin = new System.Windows.Forms.Padding(4);
            this.versionInput.Name = "versionInput";
            this.versionInput.Size = new System.Drawing.Size(252, 37);
            this.versionInput.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(542, 113);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(206, 37);
            this.label7.TabIndex = 14;
            this.label7.Text = "Manufacturer";
            // 
            // manufacturerInput
            // 
            this.manufacturerInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerInput.Location = new System.Drawing.Point(511, 154);
            this.manufacturerInput.Margin = new System.Windows.Forms.Padding(4);
            this.manufacturerInput.Name = "manufacturerInput";
            this.manufacturerInput.Size = new System.Drawing.Size(252, 37);
            this.manufacturerInput.TabIndex = 13;
            // 
            // employeePickerLabel
            // 
            this.employeePickerLabel.AutoSize = true;
            this.employeePickerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeePickerLabel.Location = new System.Drawing.Point(471, 386);
            this.employeePickerLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.employeePickerLabel.Name = "employeePickerLabel";
            this.employeePickerLabel.Size = new System.Drawing.Size(349, 37);
            this.employeePickerLabel.TabIndex = 11;
            this.employeePickerLabel.Text = "Devices using Software";
            // 
            // nameOfItemLabel
            // 
            this.nameOfItemLabel.AutoSize = true;
            this.nameOfItemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameOfItemLabel.Location = new System.Drawing.Point(525, 30);
            this.nameOfItemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.nameOfItemLabel.Name = "nameOfItemLabel";
            this.nameOfItemLabel.Size = new System.Drawing.Size(238, 37);
            this.nameOfItemLabel.TabIndex = 2;
            this.nameOfItemLabel.Text = "Software Name";
            // 
            // assetNameInput
            // 
            this.assetNameInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetNameInput.Location = new System.Drawing.Point(511, 71);
            this.assetNameInput.Margin = new System.Windows.Forms.Padding(4);
            this.assetNameInput.Name = "assetNameInput";
            this.assetNameInput.Size = new System.Drawing.Size(252, 37);
            this.assetNameInput.TabIndex = 1;
            // 
            // addSoftwareButton
            // 
            this.addSoftwareButton.Location = new System.Drawing.Point(549, 628);
            this.addSoftwareButton.Margin = new System.Windows.Forms.Padding(4);
            this.addSoftwareButton.Name = "addSoftwareButton";
            this.addSoftwareButton.Size = new System.Drawing.Size(172, 69);
            this.addSoftwareButton.TabIndex = 0;
            this.addSoftwareButton.Text = "Add";
            this.addSoftwareButton.UseVisualStyleBackColor = true;
            this.addSoftwareButton.Click += new System.EventHandler(this.addSoftwareButton_Click);
            // 
            // displayName
            // 
            this.displayName.Controls.Add(this.dataGridView1);
            this.displayName.Location = new System.Drawing.Point(8, 39);
            this.displayName.Margin = new System.Windows.Forms.Padding(4);
            this.displayName.Name = "displayName";
            this.displayName.Padding = new System.Windows.Forms.Padding(4);
            this.displayName.Size = new System.Drawing.Size(1412, 723);
            this.displayName.TabIndex = 1;
            this.displayName.Text = "Display Software";
            this.displayName.UseVisualStyleBackColor = true;
            this.displayName.Click += new System.EventHandler(this.displaySoftware_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Name,
            this.Manufacturer,
            this.Version,
            this.OperatingSystem,
            this.HID});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(14, 12);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.Size = new System.Drawing.Size(1398, 707);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 10;
            this.ID.Name = "ID";
            this.ID.Width = 200;
            // 
            // Name
            // 
            this.Name.HeaderText = "Name";
            this.Name.MinimumWidth = 10;
            this.Name.Name = "Name";
            this.Name.Width = 200;
            // 
            // Manufacturer
            // 
            this.Manufacturer.HeaderText = "Manufacturer";
            this.Manufacturer.MinimumWidth = 10;
            this.Manufacturer.Name = "Manufacturer";
            this.Manufacturer.Width = 200;
            // 
            // Version
            // 
            this.Version.HeaderText = "Version";
            this.Version.MinimumWidth = 10;
            this.Version.Name = "Version";
            this.Version.Width = 200;
            // 
            // OperatingSystem
            // 
            this.OperatingSystem.HeaderText = "Operating System";
            this.OperatingSystem.MinimumWidth = 10;
            this.OperatingSystem.Name = "OperatingSystem";
            this.OperatingSystem.Width = 200;
            // 
            // HID
            // 
            this.HID.HeaderText = "HID";
            this.HID.MinimumWidth = 10;
            this.HID.Name = "HID";
            this.HID.Width = 200;
            // 
            // deleteAsset
            // 
            this.deleteAsset.Controls.Add(this.deleteSoftwareComboBox);
            this.deleteAsset.Controls.Add(this.label1);
            this.deleteAsset.Controls.Add(this.deleteButton);
            this.deleteAsset.Location = new System.Drawing.Point(8, 39);
            this.deleteAsset.Margin = new System.Windows.Forms.Padding(4);
            this.deleteAsset.Name = "deleteAsset";
            this.deleteAsset.Size = new System.Drawing.Size(1412, 723);
            this.deleteAsset.TabIndex = 3;
            this.deleteAsset.Text = "Delete Asset";
            this.deleteAsset.UseVisualStyleBackColor = true;
            // 
            // deleteSoftwareComboBox
            // 
            this.deleteSoftwareComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteSoftwareComboBox.FormattingEnabled = true;
            this.deleteSoftwareComboBox.Location = new System.Drawing.Point(216, 271);
            this.deleteSoftwareComboBox.Margin = new System.Windows.Forms.Padding(6);
            this.deleteSoftwareComboBox.Name = "deleteSoftwareComboBox";
            this.deleteSoftwareComboBox.Size = new System.Drawing.Size(914, 81);
            this.deleteSoftwareComboBox.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(409, 112);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(483, 67);
            this.label1.TabIndex = 2;
            this.label1.Text = "Enter Software ID";
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(542, 483);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(4);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(172, 71);
            this.deleteButton.TabIndex = 1;
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // SoftwarePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1432, 788);
            this.Controls.Add(this.SoftwarePageTab);
            this.Margin = new System.Windows.Forms.Padding(6);
            //this.Name = "SoftwarePage";
            this.Text = "SoftwarePage";
            this.Load += new System.EventHandler(this.SoftwarePage_Load);
            this.SoftwarePageTab.ResumeLayout(false);
            this.AddSoftware.ResumeLayout(false);
            this.AddSoftware.PerformLayout();
            this.displayName.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.deleteAsset.ResumeLayout(false);
            this.deleteAsset.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl SoftwarePageTab;
        private System.Windows.Forms.TabPage AddSoftware;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox osInput;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox versionInput;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox manufacturerInput;
        private System.Windows.Forms.Label employeePickerLabel;
        private System.Windows.Forms.Label nameOfItemLabel;
        private System.Windows.Forms.TextBox assetNameInput;
        private System.Windows.Forms.Button addSoftwareButton;
        private System.Windows.Forms.TabPage displayName;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TabPage deleteAsset;
        private System.Windows.Forms.ComboBox deleteSoftwareComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.CheckedListBox hardwareListBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Manufacturer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Version;
        private System.Windows.Forms.DataGridViewTextBoxColumn OperatingSystem;
        private System.Windows.Forms.DataGridViewTextBoxColumn HID;
    }
}