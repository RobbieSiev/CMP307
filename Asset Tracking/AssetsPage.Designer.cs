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
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.assetIDInput = new System.Windows.Forms.NumericUpDown();
            this.updateDateTimeCheckBox = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.UpdateAssetListBox = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.updateAssetNotesInput = new System.Windows.Forms.TextBox();
            this.updateAssetDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.UpdateAssetName = new System.Windows.Forms.TextBox();
            this.updateAssetButton = new System.Windows.Forms.Button();
            this.deleteAsset = new System.Windows.Forms.TabPage();
            this.deleteAssetComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.idInput = new System.Windows.Forms.TextBox();
            this.AssetPageTab.SuspendLayout();
            this.AddAsset.SuspendLayout();
            this.displayAssets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.assetIDInput)).BeginInit();
            this.deleteAsset.SuspendLayout();
            this.SuspendLayout();
            // 
            // AssetPageTab
            // 
            this.AssetPageTab.Controls.Add(this.AddAsset);
            this.AssetPageTab.Controls.Add(this.displayAssets);
            this.AssetPageTab.Controls.Add(this.tabPage1);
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
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // manufacturerInput
            // 
            this.manufacturerInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerInput.Location = new System.Drawing.Point(427, 81);
            this.manufacturerInput.Margin = new System.Windows.Forms.Padding(2);
            this.manufacturerInput.Name = "manufacturerInput";
            this.manufacturerInput.Size = new System.Drawing.Size(128, 22);
            this.manufacturerInput.TabIndex = 13;
            this.manufacturerInput.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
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
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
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
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.assetIDInput);
            this.tabPage1.Controls.Add(this.updateDateTimeCheckBox);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.UpdateAssetListBox);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.updateAssetNotesInput);
            this.tabPage1.Controls.Add(this.updateAssetDateTimePicker);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.UpdateAssetName);
            this.tabPage1.Controls.Add(this.updateAssetButton);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(1004, 575);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "Update Asset";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(248, 11);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "Asset ID";
            // 
            // assetIDInput
            // 
            this.assetIDInput.Location = new System.Drawing.Point(237, 32);
            this.assetIDInput.Margin = new System.Windows.Forms.Padding(2);
            this.assetIDInput.Name = "assetIDInput";
            this.assetIDInput.Size = new System.Drawing.Size(60, 20);
            this.assetIDInput.TabIndex = 22;
            this.assetIDInput.ValueChanged += new System.EventHandler(this.assetIDInput_ValueChanged);
            // 
            // updateDateTimeCheckBox
            // 
            this.updateDateTimeCheckBox.AutoSize = true;
            this.updateDateTimeCheckBox.Location = new System.Drawing.Point(338, 206);
            this.updateDateTimeCheckBox.Name = "updateDateTimeCheckBox";
            this.updateDateTimeCheckBox.Size = new System.Drawing.Size(15, 14);
            this.updateDateTimeCheckBox.TabIndex = 21;
            this.updateDateTimeCheckBox.UseVisualStyleBackColor = true;
            this.updateDateTimeCheckBox.CheckedChanged += new System.EventHandler(this.UpdatedateCheckbox_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(202, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Employee assigned to asset";
            // 
            // UpdateAssetListBox
            // 
            this.UpdateAssetListBox.FormattingEnabled = true;
            this.UpdateAssetListBox.Location = new System.Drawing.Point(205, 74);
            this.UpdateAssetListBox.Name = "UpdateAssetListBox";
            this.UpdateAssetListBox.Size = new System.Drawing.Size(128, 56);
            this.UpdateAssetListBox.TabIndex = 19;
            this.UpdateAssetListBox.SelectedIndexChanged += new System.EventHandler(this.updateAssetListBoxChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(202, 243);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Asset Notes";
            // 
            // updateAssetNotesInput
            // 
            this.updateAssetNotesInput.Location = new System.Drawing.Point(205, 258);
            this.updateAssetNotesInput.Margin = new System.Windows.Forms.Padding(2);
            this.updateAssetNotesInput.Multiline = true;
            this.updateAssetNotesInput.Name = "updateAssetNotesInput";
            this.updateAssetNotesInput.Size = new System.Drawing.Size(128, 46);
            this.updateAssetNotesInput.TabIndex = 17;
            // 
            // updateAssetDateTimePicker
            // 
            this.updateAssetDateTimePicker.CalendarForeColor = System.Drawing.Color.Black;
            this.updateAssetDateTimePicker.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.updateAssetDateTimePicker.CustomFormat = "dd/MM/yyyy";
            this.updateAssetDateTimePicker.Enabled = false;
            this.updateAssetDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.updateAssetDateTimePicker.Location = new System.Drawing.Point(205, 206);
            this.updateAssetDateTimePicker.Margin = new System.Windows.Forms.Padding(2);
            this.updateAssetDateTimePicker.Name = "updateAssetDateTimePicker";
            this.updateAssetDateTimePicker.Size = new System.Drawing.Size(128, 20);
            this.updateAssetDateTimePicker.TabIndex = 16;
            this.updateAssetDateTimePicker.Value = new System.DateTime(2026, 10, 22, 0, 0, 0, 0);
            this.updateAssetDateTimePicker.ValueChanged += new System.EventHandler(this.updatePurchaseDatePickerChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(202, 191);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Asset Purchase Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(202, 142);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Name of Asset";
            // 
            // UpdateAssetName
            // 
            this.UpdateAssetName.Location = new System.Drawing.Point(205, 158);
            this.UpdateAssetName.Margin = new System.Windows.Forms.Padding(2);
            this.UpdateAssetName.Name = "UpdateAssetName";
            this.UpdateAssetName.Size = new System.Drawing.Size(128, 20);
            this.UpdateAssetName.TabIndex = 13;
            this.UpdateAssetName.TextChanged += new System.EventHandler(this.updateAssetNameInputChanged);
            // 
            // updateAssetButton
            // 
            this.updateAssetButton.Location = new System.Drawing.Point(216, 321);
            this.updateAssetButton.Margin = new System.Windows.Forms.Padding(2);
            this.updateAssetButton.Name = "updateAssetButton";
            this.updateAssetButton.Size = new System.Drawing.Size(101, 37);
            this.updateAssetButton.TabIndex = 0;
            this.updateAssetButton.Text = "Update Asset";
            this.updateAssetButton.UseVisualStyleBackColor = true;
            this.updateAssetButton.Click += new System.EventHandler(this.updateAssetButton_Click);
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
            //this.Name = "AssetsPage";
            this.Text = "Manage Assets";
            this.AssetPageTab.ResumeLayout(false);
            this.AddAsset.ResumeLayout(false);
            this.AddAsset.PerformLayout();
            this.displayAssets.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.assetIDInput)).EndInit();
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
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage deleteAsset;
        private System.Windows.Forms.TextBox idInput;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button updateAssetButton;
        private System.Windows.Forms.CheckBox updateDateTimeCheckBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox UpdateAssetListBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox updateAssetNotesInput;
        private System.Windows.Forms.DateTimePicker updateAssetDateTimePicker;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox UpdateAssetName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown assetIDInput;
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