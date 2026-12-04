namespace Asset_Tracking
{
    partial class AssetsPage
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
            this.AssetPageTab = new System.Windows.Forms.TabControl();
            this.AddAsset = new System.Windows.Forms.TabPage();
            this.employeeComboBox = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.typeInput = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.ipInput = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.modelInput = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.manufacturerInput = new System.Windows.Forms.TextBox();
            this.dateCheckbox = new System.Windows.Forms.CheckBox();
            this.employeePickerLabel = new System.Windows.Forms.Label();
            this.employeePicker = new System.Windows.Forms.ListBox();
            this.notesBoxLabel = new System.Windows.Forms.Label();
            this.notesBox = new System.Windows.Forms.TextBox();
            this.purchaseDatePicker = new System.Windows.Forms.DateTimePicker();
            this.purchaseDateLabel = new System.Windows.Forms.Label();
            this.nameOfItemLabel = new System.Windows.Forms.Label();
            this.assetNameInput = new System.Windows.Forms.TextBox();
            this.addAssetButton = new System.Windows.Forms.Button();
            this.displayAssets = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Model = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Manufacturer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PurchaseDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Employee = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deleteAsset = new System.Windows.Forms.TabPage();
            this.deleteAssetComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.idInput = new System.Windows.Forms.TextBox();
            this.AssetPageTab.SuspendLayout();
            this.AddAsset.SuspendLayout();
            this.displayAssets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.deleteAsset.SuspendLayout();
            this.SuspendLayout();
            // 
            // AssetPageTab
            // 
            this.AssetPageTab.Controls.Add(this.AddAsset);
            this.AssetPageTab.Controls.Add(this.displayAssets);
            this.AssetPageTab.Controls.Add(this.deleteAsset);
            this.AssetPageTab.Location = new System.Drawing.Point(6, 7);
            this.AssetPageTab.Margin = new System.Windows.Forms.Padding(2);
            this.AssetPageTab.Name = "AssetPageTab";
            this.AssetPageTab.SelectedIndex = 0;
            this.AssetPageTab.Size = new System.Drawing.Size(1012, 601);
            this.AssetPageTab.TabIndex = 0;
            this.AssetPageTab.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // AddAsset
            // 
            this.AddAsset.Controls.Add(this.employeeComboBox);
            this.AddAsset.Controls.Add(this.label10);
            this.AddAsset.Controls.Add(this.typeInput);
            this.AddAsset.Controls.Add(this.label9);
            this.AddAsset.Controls.Add(this.ipInput);
            this.AddAsset.Controls.Add(this.label8);
            this.AddAsset.Controls.Add(this.modelInput);
            this.AddAsset.Controls.Add(this.label7);
            this.AddAsset.Controls.Add(this.manufacturerInput);
            this.AddAsset.Controls.Add(this.dateCheckbox);
            this.AddAsset.Controls.Add(this.employeePickerLabel);
            this.AddAsset.Controls.Add(this.employeePicker);
            this.AddAsset.Controls.Add(this.notesBoxLabel);
            this.AddAsset.Controls.Add(this.notesBox);
            this.AddAsset.Controls.Add(this.purchaseDatePicker);
            this.AddAsset.Controls.Add(this.purchaseDateLabel);
            this.AddAsset.Controls.Add(this.nameOfItemLabel);
            this.AddAsset.Controls.Add(this.assetNameInput);
            this.AddAsset.Controls.Add(this.addAssetButton);
            this.AddAsset.Location = new System.Drawing.Point(4, 22);
            this.AddAsset.Margin = new System.Windows.Forms.Padding(2);
            this.AddAsset.Name = "AddAsset";
            this.AddAsset.Padding = new System.Windows.Forms.Padding(2);
            this.AddAsset.Size = new System.Drawing.Size(1004, 575);
            this.AddAsset.TabIndex = 0;
            this.AddAsset.Text = "Add Asset";
            this.AddAsset.UseVisualStyleBackColor = true;
            // 
            // employeeComboBox
            // 
            this.employeeComboBox.FormattingEnabled = true;
            this.employeeComboBox.Location = new System.Drawing.Point(427, 277);
            this.employeeComboBox.Name = "employeeComboBox";
            this.employeeComboBox.Size = new System.Drawing.Size(128, 21);
            this.employeeComboBox.TabIndex = 21;
            this.employeeComboBox.SelectedIndexChanged += new System.EventHandler(this.employeePicker_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(464, 151);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(43, 20);
            this.label10.TabIndex = 20;
            this.label10.Text = "Type";
            // 
            // typeInput
            // 
            this.typeInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.typeInput.Location = new System.Drawing.Point(427, 173);
            this.typeInput.Margin = new System.Windows.Forms.Padding(2);
            this.typeInput.Name = "typeInput";
            this.typeInput.Size = new System.Drawing.Size(128, 22);
            this.typeInput.TabIndex = 19;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(465, 197);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(24, 20);
            this.label9.TabIndex = 18;
            this.label9.Text = "IP";
            // 
            // ipInput
            // 
            this.ipInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ipInput.Location = new System.Drawing.Point(427, 219);
            this.ipInput.Margin = new System.Windows.Forms.Padding(2);
            this.ipInput.Name = "ipInput";
            this.ipInput.Size = new System.Drawing.Size(128, 22);
            this.ipInput.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(463, 105);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 20);
            this.label8.TabIndex = 16;
            this.label8.Text = "Model";
            // 
            // modelInput
            // 
            this.modelInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modelInput.Location = new System.Drawing.Point(427, 127);
            this.modelInput.Margin = new System.Windows.Forms.Padding(2);
            this.modelInput.Name = "modelInput";
            this.modelInput.Size = new System.Drawing.Size(128, 22);
            this.modelInput.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(443, 59);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 20);
            this.label7.TabIndex = 14;
            this.label7.Text = "Manufacturer";
            // 
            // manufacturerInput
            // 
            this.manufacturerInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerInput.Location = new System.Drawing.Point(427, 81);
            this.manufacturerInput.Margin = new System.Windows.Forms.Padding(2);
            this.manufacturerInput.Name = "manufacturerInput";
            this.manufacturerInput.Size = new System.Drawing.Size(128, 22);
            this.manufacturerInput.TabIndex = 13;
            // 
            // dateCheckbox
            // 
            this.dateCheckbox.AutoSize = true;
            this.dateCheckbox.Location = new System.Drawing.Point(559, 342);
            this.dateCheckbox.Name = "dateCheckbox";
            this.dateCheckbox.Size = new System.Drawing.Size(15, 14);
            this.dateCheckbox.TabIndex = 12;
            this.dateCheckbox.UseVisualStyleBackColor = true;
            this.dateCheckbox.CheckedChanged += new System.EventHandler(this.dateCheckbox_CheckedChanged);
            // 
            // employeePickerLabel
            // 
            this.employeePickerLabel.AutoSize = true;
            this.employeePickerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeePickerLabel.Location = new System.Drawing.Point(391, 254);
            this.employeePickerLabel.Name = "employeePickerLabel";
            this.employeePickerLabel.Size = new System.Drawing.Size(208, 20);
            this.employeePickerLabel.TabIndex = 11;
            this.employeePickerLabel.Text = "Employee assigned to asset";
            // 
            // employeePicker
            // 
            this.employeePicker.FormattingEnabled = true;
            this.employeePicker.Location = new System.Drawing.Point(789, 218);
            this.employeePicker.Name = "employeePicker";
            this.employeePicker.Size = new System.Drawing.Size(128, 56);
            this.employeePicker.TabIndex = 10;
            this.employeePicker.Visible = false;
            this.employeePicker.SelectedIndexChanged += new System.EventHandler(this.employeePicker_SelectedIndexChanged);
            // 
            // notesBoxLabel
            // 
            this.notesBoxLabel.AutoSize = true;
            this.notesBoxLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesBoxLabel.Location = new System.Drawing.Point(443, 372);
            this.notesBoxLabel.Name = "notesBoxLabel";
            this.notesBoxLabel.Size = new System.Drawing.Size(96, 20);
            this.notesBoxLabel.TabIndex = 9;
            this.notesBoxLabel.Text = "Asset Notes";
            // 
            // notesBox
            // 
            this.notesBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesBox.Location = new System.Drawing.Point(418, 404);
            this.notesBox.Margin = new System.Windows.Forms.Padding(2);
            this.notesBox.Multiline = true;
            this.notesBox.Name = "notesBox";
            this.notesBox.Size = new System.Drawing.Size(152, 67);
            this.notesBox.TabIndex = 8;
            // 
            // purchaseDatePicker
            // 
            this.purchaseDatePicker.CalendarForeColor = System.Drawing.Color.Black;
            this.purchaseDatePicker.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.purchaseDatePicker.CustomFormat = "dd/MM/yyyy";
            this.purchaseDatePicker.Enabled = false;
            this.purchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.purchaseDatePicker.Location = new System.Drawing.Point(419, 336);
            this.purchaseDatePicker.Margin = new System.Windows.Forms.Padding(2);
            this.purchaseDatePicker.Name = "purchaseDatePicker";
            this.purchaseDatePicker.Size = new System.Drawing.Size(128, 20);
            this.purchaseDatePicker.TabIndex = 7;
            this.purchaseDatePicker.Value = new System.DateTime(2026, 10, 22, 0, 0, 0, 0);
            this.purchaseDatePicker.ValueChanged += new System.EventHandler(this.purchaseDatePicker_ValueChanged);
            // 
            // purchaseDateLabel
            // 
            this.purchaseDateLabel.AutoSize = true;
            this.purchaseDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseDateLabel.Location = new System.Drawing.Point(414, 314);
            this.purchaseDateLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.purchaseDateLabel.Name = "purchaseDateLabel";
            this.purchaseDateLabel.Size = new System.Drawing.Size(160, 20);
            this.purchaseDateLabel.TabIndex = 6;
            this.purchaseDateLabel.Text = "Asset Purchase Date";
            // 
            // nameOfItemLabel
            // 
            this.nameOfItemLabel.AutoSize = true;
            this.nameOfItemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameOfItemLabel.Location = new System.Drawing.Point(443, 13);
            this.nameOfItemLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.nameOfItemLabel.Name = "nameOfItemLabel";
            this.nameOfItemLabel.Size = new System.Drawing.Size(96, 20);
            this.nameOfItemLabel.TabIndex = 2;
            this.nameOfItemLabel.Text = "Asset Name";
            // 
            // assetNameInput
            // 
            this.assetNameInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetNameInput.Location = new System.Drawing.Point(427, 35);
            this.assetNameInput.Margin = new System.Windows.Forms.Padding(2);
            this.assetNameInput.Name = "assetNameInput";
            this.assetNameInput.Size = new System.Drawing.Size(128, 22);
            this.assetNameInput.TabIndex = 1;
            this.assetNameInput.TextChanged += new System.EventHandler(this.assetNameInput_TextChanged);
            // 
            // addAssetButton
            // 
            this.addAssetButton.Enabled = false;
            this.addAssetButton.Location = new System.Drawing.Point(447, 507);
            this.addAssetButton.Margin = new System.Windows.Forms.Padding(2);
            this.addAssetButton.Name = "addAssetButton";
            this.addAssetButton.Size = new System.Drawing.Size(86, 36);
            this.addAssetButton.TabIndex = 0;
            this.addAssetButton.Text = "Add";
            this.addAssetButton.UseVisualStyleBackColor = true;
            this.addAssetButton.Click += new System.EventHandler(this.addAssetButton_Click);
            // 
            // displayAssets
            // 
            this.displayAssets.Controls.Add(this.dataGridView1);
            this.displayAssets.Location = new System.Drawing.Point(4, 22);
            this.displayAssets.Margin = new System.Windows.Forms.Padding(2);
            this.displayAssets.Name = "displayAssets";
            this.displayAssets.Padding = new System.Windows.Forms.Padding(2);
            this.displayAssets.Size = new System.Drawing.Size(1004, 575);
            this.displayAssets.TabIndex = 1;
            this.displayAssets.Text = "Display Assets";
            this.displayAssets.UseVisualStyleBackColor = true;
            this.displayAssets.Click += new System.EventHandler(this.displayAssets_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Name,
            this.Model,
            this.Type,
            this.Manufacturer,
            this.IP,
            this.PurchaseDate,
            this.Employee,
            this.Notes});
            this.dataGridView1.Location = new System.Drawing.Point(7, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1014, 564);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            // 
            // Name
            // 
            this.Name.HeaderText = "Name";
            this.Name.Name = "Name";
            // 
            // Model
            // 
            this.Model.HeaderText = "Model";
            this.Model.Name = "Model";
            // 
            // Type
            // 
            this.Type.HeaderText = "Type";
            this.Type.Name = "Type";
            // 
            // Manufacturer
            // 
            this.Manufacturer.HeaderText = "Manufacturer";
            this.Manufacturer.Name = "Manufacturer";
            // 
            // IP
            // 
            this.IP.HeaderText = "IP";
            this.IP.Name = "IP";
            // 
            // PurchaseDate
            // 
            this.PurchaseDate.HeaderText = "Purchase Date";
            this.PurchaseDate.Name = "PurchaseDate";
            // 
            // Employee
            // 
            this.Employee.HeaderText = "Employee";
            this.Employee.Name = "Employee";
            this.Employee.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Employee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Notes
            // 
            this.Notes.HeaderText = "Notes";
            this.Notes.Name = "Notes";
            // 
            // deleteAsset
            // 
            this.deleteAsset.Controls.Add(this.deleteAssetComboBox);
            this.deleteAsset.Controls.Add(this.label1);
            this.deleteAsset.Controls.Add(this.deleteButton);
            this.deleteAsset.Controls.Add(this.idInput);
            this.deleteAsset.Location = new System.Drawing.Point(4, 22);
            this.deleteAsset.Margin = new System.Windows.Forms.Padding(2);
            this.deleteAsset.Name = "deleteAsset";
            this.deleteAsset.Size = new System.Drawing.Size(1004, 575);
            this.deleteAsset.TabIndex = 3;
            this.deleteAsset.Text = "Delete Asset";
            this.deleteAsset.UseVisualStyleBackColor = true;
            // 
            // deleteAssetComboBox
            // 
            this.deleteAssetComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteAssetComboBox.FormattingEnabled = true;
            this.deleteAssetComboBox.Location = new System.Drawing.Point(245, 183);
            this.deleteAssetComboBox.Name = "deleteAssetComboBox";
            this.deleteAssetComboBox.Size = new System.Drawing.Size(459, 45);
            this.deleteAssetComboBox.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(357, 99);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 33);
            this.label1.TabIndex = 2;
            this.label1.Text = "Enter Asset ID";
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(415, 312);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(2);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(86, 37);
            this.deleteButton.TabIndex = 1;
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_click);
            // 
            // idInput
            // 
            this.idInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idInput.Location = new System.Drawing.Point(793, 157);
            this.idInput.Margin = new System.Windows.Forms.Padding(2);
            this.idInput.Name = "idInput";
            this.idInput.Size = new System.Drawing.Size(52, 38);
            this.idInput.TabIndex = 0;
            this.idInput.Text = "ID";
            this.idInput.Visible = false;
            // 
            // AssetsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1029, 610);
            this.Controls.Add(this.AssetPageTab);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Text = "AssetsPage";
            this.AssetPageTab.ResumeLayout(false);
            this.AddAsset.ResumeLayout(false);
            this.AddAsset.PerformLayout();
            this.displayAssets.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.deleteAsset.ResumeLayout(false);
            this.deleteAsset.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl AssetPageTab;
        private System.Windows.Forms.TabPage AddAsset;
        private System.Windows.Forms.Label nameOfItemLabel;
        private System.Windows.Forms.TextBox assetNameInput;
        private System.Windows.Forms.Button addAssetButton;
        private System.Windows.Forms.DateTimePicker purchaseDatePicker;
        private System.Windows.Forms.Label purchaseDateLabel;
        private System.Windows.Forms.TextBox notesBox;
        private System.Windows.Forms.Label notesBoxLabel;
        private System.Windows.Forms.ListBox employeePicker;
        private System.Windows.Forms.Label employeePickerLabel;
        private System.Windows.Forms.TabPage displayAssets;
        private System.Windows.Forms.CheckBox dateCheckbox;
        private System.Windows.Forms.TabPage deleteAsset;
        private System.Windows.Forms.TextBox idInput;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox typeInput;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox ipInput;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox modelInput;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox manufacturerInput;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox employeeComboBox;
        private System.Windows.Forms.ComboBox deleteAssetComboBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Model;
        private System.Windows.Forms.DataGridViewTextBoxColumn Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Manufacturer;
        private System.Windows.Forms.DataGridViewTextBoxColumn IP;
        private System.Windows.Forms.DataGridViewTextBoxColumn PurchaseDate;
        private System.Windows.Forms.DataGridViewComboBoxColumn Employee;
        private System.Windows.Forms.DataGridViewTextBoxColumn Notes;
    }
}