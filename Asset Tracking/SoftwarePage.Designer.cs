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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.deleteSoftware = new System.Windows.Forms.TabPage();
            this.deleteSoftwareComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.softwareLinkedToAsset = new System.Windows.Forms.TabPage();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.softwareName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Manufacturer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Version = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OperatingSystem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.linkButton = new System.Windows.Forms.Button();
            this.softwareComboBox = new System.Windows.Forms.ComboBox();
            this.hardwareComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.SoftwarePageTab.SuspendLayout();
            this.AddSoftware.SuspendLayout();
            this.displayName.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.deleteSoftware.SuspendLayout();
            this.softwareLinkedToAsset.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // SoftwarePageTab
            // 
            this.SoftwarePageTab.Controls.Add(this.AddSoftware);
            this.SoftwarePageTab.Controls.Add(this.displayName);
            this.SoftwarePageTab.Controls.Add(this.deleteSoftware);
            this.SoftwarePageTab.Controls.Add(this.softwareLinkedToAsset);
            this.SoftwarePageTab.Controls.Add(this.tabPage1);
            this.SoftwarePageTab.Location = new System.Drawing.Point(3, 8);
            this.SoftwarePageTab.Margin = new System.Windows.Forms.Padding(2);
            this.SoftwarePageTab.Name = "SoftwarePageTab";
            this.SoftwarePageTab.SelectedIndex = 0;
            this.SoftwarePageTab.Size = new System.Drawing.Size(714, 403);
            this.SoftwarePageTab.TabIndex = 1;
            this.SoftwarePageTab.SelectedIndexChanged += new System.EventHandler(this.SoftwarePageTab_SelectedIndexChanged);
            // 
            // AddSoftware
            // 
            this.AddSoftware.Controls.Add(this.label5);
            this.AddSoftware.Controls.Add(this.label4);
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
            this.AddSoftware.Location = new System.Drawing.Point(4, 22);
            this.AddSoftware.Margin = new System.Windows.Forms.Padding(2);
            this.AddSoftware.Name = "AddSoftware";
            this.AddSoftware.Padding = new System.Windows.Forms.Padding(2);
            this.AddSoftware.Size = new System.Drawing.Size(706, 377);
            this.AddSoftware.TabIndex = 0;
            this.AddSoftware.Text = "Add Software";
            this.AddSoftware.UseVisualStyleBackColor = true;
            this.AddSoftware.Click += new System.EventHandler(this.AddSoftware_Click);
            // 
            // hardwareListBox
            // 
            this.hardwareListBox.FormattingEnabled = true;
            this.hardwareListBox.Location = new System.Drawing.Point(200, 234);
            this.hardwareListBox.Name = "hardwareListBox";
            this.hardwareListBox.Size = new System.Drawing.Size(253, 79);
            this.hardwareListBox.TabIndex = 21;
            this.hardwareListBox.SelectedIndexChanged += new System.EventHandler(this.hardwareListBox_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(245, 107);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(136, 20);
            this.label10.TabIndex = 20;
            this.label10.Text = "Operating System";
            // 
            // osInput
            // 
            this.osInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.osInput.Location = new System.Drawing.Point(200, 133);
            this.osInput.Margin = new System.Windows.Forms.Padding(2);
            this.osInput.Name = "osInput";
            this.osInput.Size = new System.Drawing.Size(253, 22);
            this.osInput.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(285, 153);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 20);
            this.label8.TabIndex = 16;
            this.label8.Text = "Version";
            // 
            // versionInput
            // 
            this.versionInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.versionInput.Location = new System.Drawing.Point(200, 175);
            this.versionInput.Margin = new System.Windows.Forms.Padding(2);
            this.versionInput.Name = "versionInput";
            this.versionInput.Size = new System.Drawing.Size(253, 22);
            this.versionInput.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(271, 59);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 20);
            this.label7.TabIndex = 14;
            this.label7.Text = "Manufacturer";
            // 
            // manufacturerInput
            // 
            this.manufacturerInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerInput.Location = new System.Drawing.Point(200, 80);
            this.manufacturerInput.Margin = new System.Windows.Forms.Padding(2);
            this.manufacturerInput.Name = "manufacturerInput";
            this.manufacturerInput.Size = new System.Drawing.Size(253, 22);
            this.manufacturerInput.TabIndex = 13;
            // 
            // employeePickerLabel
            // 
            this.employeePickerLabel.AutoSize = true;
            this.employeePickerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeePickerLabel.Location = new System.Drawing.Point(236, 201);
            this.employeePickerLabel.Name = "employeePickerLabel";
            this.employeePickerLabel.Size = new System.Drawing.Size(175, 20);
            this.employeePickerLabel.TabIndex = 11;
            this.employeePickerLabel.Text = "Devices using Software";
            // 
            // nameOfItemLabel
            // 
            this.nameOfItemLabel.AutoSize = true;
            this.nameOfItemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameOfItemLabel.Location = new System.Drawing.Point(262, 16);
            this.nameOfItemLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.nameOfItemLabel.Name = "nameOfItemLabel";
            this.nameOfItemLabel.Size = new System.Drawing.Size(119, 20);
            this.nameOfItemLabel.TabIndex = 2;
            this.nameOfItemLabel.Text = "Software Name";
            // 
            // assetNameInput
            // 
            this.assetNameInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetNameInput.Location = new System.Drawing.Point(200, 37);
            this.assetNameInput.Margin = new System.Windows.Forms.Padding(2);
            this.assetNameInput.Name = "assetNameInput";
            this.assetNameInput.Size = new System.Drawing.Size(253, 22);
            this.assetNameInput.TabIndex = 1;
            this.assetNameInput.TextChanged += new System.EventHandler(this.assetNameInput_TextChanged);
            // 
            // addSoftwareButton
            // 
            this.addSoftwareButton.Enabled = false;
            this.addSoftwareButton.Location = new System.Drawing.Point(295, 333);
            this.addSoftwareButton.Margin = new System.Windows.Forms.Padding(2);
            this.addSoftwareButton.Name = "addSoftwareButton";
            this.addSoftwareButton.Size = new System.Drawing.Size(86, 36);
            this.addSoftwareButton.TabIndex = 0;
            this.addSoftwareButton.Text = "Add";
            this.addSoftwareButton.UseVisualStyleBackColor = true;
            this.addSoftwareButton.Click += new System.EventHandler(this.addSoftwareButton_Click);
            // 
            // displayName
            // 
            this.displayName.Controls.Add(this.label6);
            this.displayName.Controls.Add(this.dataGridView1);
            this.displayName.Location = new System.Drawing.Point(4, 22);
            this.displayName.Margin = new System.Windows.Forms.Padding(2);
            this.displayName.Name = "displayName";
            this.displayName.Padding = new System.Windows.Forms.Padding(2);
            this.displayName.Size = new System.Drawing.Size(706, 377);
            this.displayName.TabIndex = 1;
            this.displayName.Text = "Display Software";
            this.displayName.UseVisualStyleBackColor = true;
            this.displayName.Click += new System.EventHandler(this.displaySoftware_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.softwareName,
            this.Manufacturer,
            this.Version,
            this.OperatingSystem});
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle17;
            this.dataGridView1.Location = new System.Drawing.Point(7, 6);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.Size = new System.Drawing.Size(699, 368);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            // 
            // deleteSoftware
            // 
            this.deleteSoftware.Controls.Add(this.label9);
            this.deleteSoftware.Controls.Add(this.deleteSoftwareComboBox);
            this.deleteSoftware.Controls.Add(this.label1);
            this.deleteSoftware.Controls.Add(this.deleteButton);
            this.deleteSoftware.Location = new System.Drawing.Point(4, 22);
            this.deleteSoftware.Margin = new System.Windows.Forms.Padding(2);
            this.deleteSoftware.Name = "deleteSoftware";
            this.deleteSoftware.Size = new System.Drawing.Size(706, 377);
            this.deleteSoftware.TabIndex = 3;
            this.deleteSoftware.Text = "Delete Software";
            this.deleteSoftware.UseVisualStyleBackColor = true;
            // 
            // deleteSoftwareComboBox
            // 
            this.deleteSoftwareComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteSoftwareComboBox.FormattingEnabled = true;
            this.deleteSoftwareComboBox.Location = new System.Drawing.Point(108, 141);
            this.deleteSoftwareComboBox.Name = "deleteSoftwareComboBox";
            this.deleteSoftwareComboBox.Size = new System.Drawing.Size(459, 45);
            this.deleteSoftwareComboBox.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(204, 58);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 33);
            this.label1.TabIndex = 2;
            this.label1.Text = "Enter Software ID";
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.Crimson;
            this.deleteButton.Location = new System.Drawing.Point(271, 251);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(2);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(86, 37);
            this.deleteButton.TabIndex = 1;
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // softwareLinkedToAsset
            // 
            this.softwareLinkedToAsset.Controls.Add(this.dataGridView2);
            this.softwareLinkedToAsset.Location = new System.Drawing.Point(4, 22);
            this.softwareLinkedToAsset.Name = "softwareLinkedToAsset";
            this.softwareLinkedToAsset.Padding = new System.Windows.Forms.Padding(3);
            this.softwareLinkedToAsset.Size = new System.Drawing.Size(706, 377);
            this.softwareLinkedToAsset.TabIndex = 4;
            this.softwareLinkedToAsset.Text = "Display Assets with Software";
            this.softwareLinkedToAsset.UseVisualStyleBackColor = true;
            this.softwareLinkedToAsset.Click += new System.EventHandler(this.softwareLinkedToAsset_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(3, 3);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(697, 365);
            this.dataGridView2.TabIndex = 0;
            // 
            // ID
            // 
            this.ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 10;
            this.ID.Name = "ID";
            this.ID.Width = 43;
            // 
            // softwareName
            // 
            this.softwareName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.softwareName.HeaderText = "Name";
            this.softwareName.MinimumWidth = 10;
            this.softwareName.Name = "softwareName";
            this.softwareName.Width = 60;
            // 
            // Manufacturer
            // 
            this.Manufacturer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Manufacturer.HeaderText = "Manufacturer";
            this.Manufacturer.MinimumWidth = 10;
            this.Manufacturer.Name = "Manufacturer";
            this.Manufacturer.Width = 95;
            // 
            // Version
            // 
            this.Version.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Version.HeaderText = "Version";
            this.Version.MinimumWidth = 10;
            this.Version.Name = "Version";
            this.Version.Width = 67;
            // 
            // OperatingSystem
            // 
            this.OperatingSystem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.OperatingSystem.HeaderText = "Operating System";
            this.OperatingSystem.MinimumWidth = 10;
            this.OperatingSystem.Name = "OperatingSystem";
            this.OperatingSystem.Width = 106;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label11);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.hardwareComboBox);
            this.tabPage1.Controls.Add(this.softwareComboBox);
            this.tabPage1.Controls.Add(this.linkButton);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(706, 377);
            this.tabPage1.TabIndex = 5;
            this.tabPage1.Text = "Add SoftwareHardware link";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // linkButton
            // 
            this.linkButton.Location = new System.Drawing.Point(328, 290);
            this.linkButton.Name = "linkButton";
            this.linkButton.Size = new System.Drawing.Size(75, 23);
            this.linkButton.TabIndex = 0;
            this.linkButton.Text = "Link";
            this.linkButton.UseVisualStyleBackColor = true;
            this.linkButton.Click += new System.EventHandler(this.linkButton_Click);
            // 
            // softwareComboBox
            // 
            this.softwareComboBox.FormattingEnabled = true;
            this.softwareComboBox.Location = new System.Drawing.Point(307, 103);
            this.softwareComboBox.Name = "softwareComboBox";
            this.softwareComboBox.Size = new System.Drawing.Size(121, 21);
            this.softwareComboBox.TabIndex = 1;
            // 
            // hardwareComboBox
            // 
            this.hardwareComboBox.FormattingEnabled = true;
            this.hardwareComboBox.Location = new System.Drawing.Point(310, 206);
            this.hardwareComboBox.Name = "hardwareComboBox";
            this.hardwareComboBox.Size = new System.Drawing.Size(121, 21);
            this.hardwareComboBox.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(311, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Select Software to Link";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(307, 176);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Select Hardware to Link";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(286, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Add Software";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(471, 261);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 26);
            this.label5.TabIndex = 23;
            this.label5.Text = "Select 1 or more assets\r\nto link software to";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(504, 358);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(197, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "You can edit Software by changing cells";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(250, 116);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(126, 13);
            this.label9.TabIndex = 4;
            this.label9.Text = "Select Software to delete";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(184, 21);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(385, 37);
            this.label11.TabIndex = 5;
            this.label11.Text = "Link software to hardware";
            // 
            // SoftwarePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(716, 410);
            this.Controls.Add(this.SoftwarePageTab);
            this.Name = "SoftwarePage";
            this.Text = "SoftwarePage";
            this.Load += new System.EventHandler(this.SoftwarePage_Load);
            this.SoftwarePageTab.ResumeLayout(false);
            this.AddSoftware.ResumeLayout(false);
            this.AddSoftware.PerformLayout();
            this.displayName.ResumeLayout(false);
            this.displayName.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.deleteSoftware.ResumeLayout(false);
            this.deleteSoftware.PerformLayout();
            this.softwareLinkedToAsset.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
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
        private System.Windows.Forms.TabPage deleteSoftware;
        private System.Windows.Forms.ComboBox deleteSoftwareComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.CheckedListBox hardwareListBox;
        private System.Windows.Forms.TabPage softwareLinkedToAsset;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn softwareName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Manufacturer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Version;
        private System.Windows.Forms.DataGridViewTextBoxColumn OperatingSystem;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox hardwareComboBox;
        private System.Windows.Forms.ComboBox softwareComboBox;
        private System.Windows.Forms.Button linkButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
    }
}