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
            this.UpdateAsset = new System.Windows.Forms.TabControl();
            this.AddAsset = new System.Windows.Forms.TabPage();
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
            this.assetTable = new System.Windows.Forms.TableLayoutPanel();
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
            this.label1 = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.idInput = new System.Windows.Forms.TextBox();
            this.UpdateAsset.SuspendLayout();
            this.AddAsset.SuspendLayout();
            this.displayAssets.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.assetIDInput)).BeginInit();
            this.deleteAsset.SuspendLayout();
            this.SuspendLayout();
            // 
            // UpdateAsset
            // 
            this.UpdateAsset.Controls.Add(this.AddAsset);
            this.UpdateAsset.Controls.Add(this.displayAssets);
            this.UpdateAsset.Controls.Add(this.tabPage1);
            this.UpdateAsset.Controls.Add(this.deleteAsset);
            this.UpdateAsset.Location = new System.Drawing.Point(12, 13);
            this.UpdateAsset.Margin = new System.Windows.Forms.Padding(4);
            this.UpdateAsset.Name = "UpdateAsset";
            this.UpdateAsset.SelectedIndex = 0;
            this.UpdateAsset.Size = new System.Drawing.Size(1124, 742);
            this.UpdateAsset.TabIndex = 0;
            this.UpdateAsset.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            //this.UpdateAsset.Click += new System.EventHandler(this.UpdateAsset_Click);
            // 
            // AddAsset
            // 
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
            this.AddAsset.Location = new System.Drawing.Point(8, 39);
            this.AddAsset.Margin = new System.Windows.Forms.Padding(4);
            this.AddAsset.Name = "AddAsset";
            this.AddAsset.Padding = new System.Windows.Forms.Padding(4);
            this.AddAsset.Size = new System.Drawing.Size(1108, 695);
            this.AddAsset.TabIndex = 0;
            this.AddAsset.Text = "Add Asset";
            this.AddAsset.UseVisualStyleBackColor = true;
            // 
            // dateCheckbox
            // 
            this.dateCheckbox.AutoSize = true;
            this.dateCheckbox.Location = new System.Drawing.Point(696, 348);
            this.dateCheckbox.Margin = new System.Windows.Forms.Padding(6);
            this.dateCheckbox.Name = "dateCheckbox";
            this.dateCheckbox.Size = new System.Drawing.Size(28, 27);
            this.dateCheckbox.TabIndex = 12;
            this.dateCheckbox.UseVisualStyleBackColor = true;
            this.dateCheckbox.CheckedChanged += new System.EventHandler(this.dateCheckbox_CheckedChanged);
            // 
            // employeePickerLabel
            // 
            this.employeePickerLabel.AutoSize = true;
            this.employeePickerLabel.Location = new System.Drawing.Point(424, 63);
            this.employeePickerLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.employeePickerLabel.Name = "employeePickerLabel";
            this.employeePickerLabel.Size = new System.Drawing.Size(282, 25);
            this.employeePickerLabel.TabIndex = 11;
            this.employeePickerLabel.Text = "Employee assigned to asset";
            // 
            // employeePicker
            // 
            this.employeePicker.FormattingEnabled = true;
            this.employeePicker.ItemHeight = 25;
            this.employeePicker.Location = new System.Drawing.Point(430, 94);
            this.employeePicker.Margin = new System.Windows.Forms.Padding(6);
            this.employeePicker.Name = "employeePicker";
            this.employeePicker.Size = new System.Drawing.Size(252, 104);
            this.employeePicker.TabIndex = 10;
            this.employeePicker.SelectedIndexChanged += new System.EventHandler(this.employeePicker_SelectedIndexChanged);
            // 
            // notesBoxLabel
            // 
            this.notesBoxLabel.AutoSize = true;
            this.notesBoxLabel.Location = new System.Drawing.Point(424, 419);
            this.notesBoxLabel.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.notesBoxLabel.Name = "notesBoxLabel";
            this.notesBoxLabel.Size = new System.Drawing.Size(128, 25);
            this.notesBoxLabel.TabIndex = 9;
            this.notesBoxLabel.Text = "Asset Notes";
            // 
            // notesBox
            // 
            this.notesBox.Location = new System.Drawing.Point(430, 448);
            this.notesBox.Margin = new System.Windows.Forms.Padding(4);
            this.notesBox.Multiline = true;
            this.notesBox.Name = "notesBox";
            this.notesBox.Size = new System.Drawing.Size(252, 85);
            this.notesBox.TabIndex = 8;
            // 
            // purchaseDatePicker
            // 
            this.purchaseDatePicker.CalendarForeColor = System.Drawing.Color.Black;
            this.purchaseDatePicker.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.purchaseDatePicker.CustomFormat = "dd/MM/yyyy";
            this.purchaseDatePicker.Enabled = false;
            this.purchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.purchaseDatePicker.Location = new System.Drawing.Point(430, 348);
            this.purchaseDatePicker.Margin = new System.Windows.Forms.Padding(4);
            this.purchaseDatePicker.Name = "purchaseDatePicker";
            this.purchaseDatePicker.Size = new System.Drawing.Size(252, 31);
            this.purchaseDatePicker.TabIndex = 7;
            this.purchaseDatePicker.Value = new System.DateTime(2026, 10, 22, 0, 0, 0, 0);
            this.purchaseDatePicker.ValueChanged += new System.EventHandler(this.purchaseDatePicker_ValueChanged);
            // 
            // purchaseDateLabel
            // 
            this.purchaseDateLabel.AutoSize = true;
            this.purchaseDateLabel.Location = new System.Drawing.Point(424, 319);
            this.purchaseDateLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.purchaseDateLabel.Name = "purchaseDateLabel";
            this.purchaseDateLabel.Size = new System.Drawing.Size(214, 25);
            this.purchaseDateLabel.TabIndex = 6;
            this.purchaseDateLabel.Text = "Asset Purchase Date";
            // 
            // nameOfItemLabel
            // 
            this.nameOfItemLabel.AutoSize = true;
            this.nameOfItemLabel.Location = new System.Drawing.Point(424, 225);
            this.nameOfItemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.nameOfItemLabel.Name = "nameOfItemLabel";
            this.nameOfItemLabel.Size = new System.Drawing.Size(152, 25);
            this.nameOfItemLabel.TabIndex = 2;
            this.nameOfItemLabel.Text = "Name of Asset";
            // 
            // assetNameInput
            // 
            this.assetNameInput.Location = new System.Drawing.Point(430, 254);
            this.assetNameInput.Margin = new System.Windows.Forms.Padding(4);
            this.assetNameInput.Name = "assetNameInput";
            this.assetNameInput.Size = new System.Drawing.Size(252, 31);
            this.assetNameInput.TabIndex = 1;
            this.assetNameInput.TextChanged += new System.EventHandler(this.assetNameInput_TextChanged);
            // 
            // addAssetButton
            // 
            this.addAssetButton.Enabled = false;
            this.addAssetButton.Location = new System.Drawing.Point(502, 569);
            this.addAssetButton.Margin = new System.Windows.Forms.Padding(4);
            this.addAssetButton.Name = "addAssetButton";
            this.addAssetButton.Size = new System.Drawing.Size(100, 44);
            this.addAssetButton.TabIndex = 0;
            this.addAssetButton.Text = "Add";
            this.addAssetButton.UseVisualStyleBackColor = true;
            this.addAssetButton.Click += new System.EventHandler(this.addAssetButton_Click);
            // 
            // displayAssets
            // 
            this.displayAssets.Controls.Add(this.assetTable);
            this.displayAssets.Location = new System.Drawing.Point(8, 39);
            this.displayAssets.Margin = new System.Windows.Forms.Padding(4);
            this.displayAssets.Name = "displayAssets";
            this.displayAssets.Padding = new System.Windows.Forms.Padding(4);
            this.displayAssets.Size = new System.Drawing.Size(1108, 695);
            this.displayAssets.TabIndex = 1;
            this.displayAssets.Text = "Display Assets";
            this.displayAssets.UseVisualStyleBackColor = true;
            this.displayAssets.Click += new System.EventHandler(this.displayAssets_Click);
            // 
            // assetTable
            // 
            this.assetTable.AutoScroll = true;
            this.assetTable.ColumnCount = 5;
            this.assetTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.assetTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.assetTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.assetTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.assetTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.assetTable.Location = new System.Drawing.Point(4, 0);
            this.assetTable.Margin = new System.Windows.Forms.Padding(6);
            this.assetTable.Name = "assetTable";
            this.assetTable.RowCount = 1;
            this.assetTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.assetTable.Size = new System.Drawing.Size(1098, 687);
            this.assetTable.TabIndex = 1;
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
            this.tabPage1.Location = new System.Drawing.Point(8, 39);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1108, 695);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "Update Asset";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.updateAssets_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(497, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 25);
            this.label6.TabIndex = 23;
            this.label6.Text = "Asset ID";
            // 
            // assetIDInput
            // 
            this.assetIDInput.Location = new System.Drawing.Point(474, 62);
            this.assetIDInput.Name = "assetIDInput";
            this.assetIDInput.Size = new System.Drawing.Size(120, 31);
            this.assetIDInput.TabIndex = 22;
            this.assetIDInput.ValueChanged += new System.EventHandler(this.assetIDInput_ValueChanged);
            // 
            // updateDateTimeCheckBox
            // 
            this.updateDateTimeCheckBox.AutoSize = true;
            this.updateDateTimeCheckBox.Location = new System.Drawing.Point(676, 397);
            this.updateDateTimeCheckBox.Margin = new System.Windows.Forms.Padding(6);
            this.updateDateTimeCheckBox.Name = "updateDateTimeCheckBox";
            this.updateDateTimeCheckBox.Size = new System.Drawing.Size(28, 27);
            this.updateDateTimeCheckBox.TabIndex = 21;
            this.updateDateTimeCheckBox.UseVisualStyleBackColor = true;
            this.updateDateTimeCheckBox.CheckedChanged += new System.EventHandler(this.UpdatedateCheckbox_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(404, 112);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(282, 25);
            this.label2.TabIndex = 20;
            this.label2.Text = "Employee assigned to asset";
            // 
            // UpdateAssetListBox
            // 
            this.UpdateAssetListBox.FormattingEnabled = true;
            this.UpdateAssetListBox.ItemHeight = 25;
            this.UpdateAssetListBox.Location = new System.Drawing.Point(410, 143);
            this.UpdateAssetListBox.Margin = new System.Windows.Forms.Padding(6);
            this.UpdateAssetListBox.Name = "UpdateAssetListBox";
            this.UpdateAssetListBox.Size = new System.Drawing.Size(252, 104);
            this.UpdateAssetListBox.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(404, 468);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 25);
            this.label3.TabIndex = 18;
            this.label3.Text = "Asset Notes";
            // 
            // updateAssetNotesInput
            // 
            this.updateAssetNotesInput.Location = new System.Drawing.Point(410, 497);
            this.updateAssetNotesInput.Margin = new System.Windows.Forms.Padding(4);
            this.updateAssetNotesInput.Multiline = true;
            this.updateAssetNotesInput.Name = "updateAssetNotesInput";
            this.updateAssetNotesInput.Size = new System.Drawing.Size(252, 85);
            this.updateAssetNotesInput.TabIndex = 17;
            // 
            // updateAssetDateTimePicker
            // 
            this.updateAssetDateTimePicker.CalendarForeColor = System.Drawing.Color.Black;
            this.updateAssetDateTimePicker.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.updateAssetDateTimePicker.CustomFormat = "dd/MM/yyyy";
            this.updateAssetDateTimePicker.Enabled = false;
            this.updateAssetDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.updateAssetDateTimePicker.Location = new System.Drawing.Point(410, 397);
            this.updateAssetDateTimePicker.Margin = new System.Windows.Forms.Padding(4);
            this.updateAssetDateTimePicker.Name = "updateAssetDateTimePicker";
            this.updateAssetDateTimePicker.Size = new System.Drawing.Size(252, 31);
            this.updateAssetDateTimePicker.TabIndex = 16;
            this.updateAssetDateTimePicker.Value = new System.DateTime(2026, 10, 22, 0, 0, 0, 0);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(404, 368);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(214, 25);
            this.label4.TabIndex = 15;
            this.label4.Text = "Asset Purchase Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(404, 274);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(152, 25);
            this.label5.TabIndex = 14;
            this.label5.Text = "Name of Asset";
            // 
            // UpdateAssetName
            // 
            this.UpdateAssetName.Location = new System.Drawing.Point(410, 303);
            this.UpdateAssetName.Margin = new System.Windows.Forms.Padding(4);
            this.UpdateAssetName.Name = "UpdateAssetName";
            this.UpdateAssetName.Size = new System.Drawing.Size(252, 31);
            this.UpdateAssetName.TabIndex = 13;
            // 
            // updateAssetButton
            // 
            this.updateAssetButton.Location = new System.Drawing.Point(432, 618);
            this.updateAssetButton.Name = "updateAssetButton";
            this.updateAssetButton.Size = new System.Drawing.Size(202, 71);
            this.updateAssetButton.TabIndex = 0;
            this.updateAssetButton.Text = "Update Asset";
            this.updateAssetButton.UseVisualStyleBackColor = true;
            this.updateAssetButton.Click += new System.EventHandler(this.updateAssetButton_Click);
            // 
            // deleteAsset
            // 
            this.deleteAsset.Controls.Add(this.label1);
            this.deleteAsset.Controls.Add(this.deleteButton);
            this.deleteAsset.Controls.Add(this.idInput);
            this.deleteAsset.Location = new System.Drawing.Point(8, 39);
            this.deleteAsset.Name = "deleteAsset";
            this.deleteAsset.Size = new System.Drawing.Size(1108, 695);
            this.deleteAsset.TabIndex = 3;
            this.deleteAsset.Text = "Delete Asset";
            this.deleteAsset.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(346, 259);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Enter Asset ID";
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(315, 468);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(171, 71);
            this.deleteButton.TabIndex = 1;
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_click);
            // 
            // idInput
            // 
            this.idInput.Location = new System.Drawing.Point(355, 324);
            this.idInput.Name = "idInput";
            this.idInput.Size = new System.Drawing.Size(100, 31);
            this.idInput.TabIndex = 0;
            this.idInput.Text = "ID";
            //this.idInput.TextChanged += new System.EventHandler(this.idInput_TextChanged);
            // 
            // AssetsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 777);
            this.Controls.Add(this.UpdateAsset);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AssetsPage";
            this.Text = "Manage Assets";
            this.UpdateAsset.ResumeLayout(false);
            this.AddAsset.ResumeLayout(false);
            this.AddAsset.PerformLayout();
            this.displayAssets.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.assetIDInput)).EndInit();
            this.deleteAsset.ResumeLayout(false);
            this.deleteAsset.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl UpdateAsset;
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
        private System.Windows.Forms.TableLayoutPanel assetTable;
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
    }
}