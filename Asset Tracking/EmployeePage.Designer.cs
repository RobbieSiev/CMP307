namespace Asset_Tracking
{
    partial class EmployeePage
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
            this.UpdateEmployee = new System.Windows.Forms.TabControl();
            this.AddEmployee = new System.Windows.Forms.TabPage();
            this.departmentComboBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.employeeSurnameInput = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.employeePassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.employeeEmailInput = new System.Windows.Forms.TextBox();
            this.nameOfItemLabel = new System.Windows.Forms.Label();
            this.employeeFNameInput = new System.Windows.Forms.TextBox();
            this.addemployeeButton = new System.Windows.Forms.Button();
            this.displayEmployee = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.updateEmployeeTab = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.employeeIDInput = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.UpdateEmployeeName = new System.Windows.Forms.TextBox();
            this.updateEmployeeButton = new System.Windows.Forms.Button();
            this.deleteEmployee = new System.Windows.Forms.TabPage();
            this.employeeIDLabel = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            this.idInput = new System.Windows.Forms.TextBox();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Firstname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Surname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Department = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deleteEmployeeComboBox = new System.Windows.Forms.ComboBox();
            this.UpdateEmployee.SuspendLayout();
            this.AddEmployee.SuspendLayout();
            this.displayEmployee.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.updateEmployeeTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeeIDInput)).BeginInit();
            this.deleteEmployee.SuspendLayout();
            this.SuspendLayout();
            // 
            // UpdateEmployee
            // 
            this.UpdateEmployee.Controls.Add(this.AddEmployee);
            this.UpdateEmployee.Controls.Add(this.displayEmployee);
            this.UpdateEmployee.Controls.Add(this.updateEmployeeTab);
            this.UpdateEmployee.Controls.Add(this.deleteEmployee);
            this.UpdateEmployee.Location = new System.Drawing.Point(2, 2);
            this.UpdateEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.UpdateEmployee.Name = "UpdateEmployee";
            this.UpdateEmployee.SelectedIndex = 0;
            this.UpdateEmployee.Size = new System.Drawing.Size(562, 386);
            this.UpdateEmployee.TabIndex = 1;
            this.UpdateEmployee.SelectedIndexChanged += new System.EventHandler(this.UpdateEmployee_SelectedIndexChanged);
            // 
            // AddEmployee
            // 
            this.AddEmployee.Controls.Add(this.departmentComboBox);
            this.AddEmployee.Controls.Add(this.label4);
            this.AddEmployee.Controls.Add(this.label3);
            this.AddEmployee.Controls.Add(this.employeeSurnameInput);
            this.AddEmployee.Controls.Add(this.label2);
            this.AddEmployee.Controls.Add(this.employeePassword);
            this.AddEmployee.Controls.Add(this.label1);
            this.AddEmployee.Controls.Add(this.employeeEmailInput);
            this.AddEmployee.Controls.Add(this.nameOfItemLabel);
            this.AddEmployee.Controls.Add(this.employeeFNameInput);
            this.AddEmployee.Controls.Add(this.addemployeeButton);
            this.AddEmployee.Location = new System.Drawing.Point(4, 22);
            this.AddEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.AddEmployee.Name = "AddEmployee";
            this.AddEmployee.Padding = new System.Windows.Forms.Padding(2);
            this.AddEmployee.Size = new System.Drawing.Size(554, 360);
            this.AddEmployee.TabIndex = 0;
            this.AddEmployee.Text = "Add Employee";
            this.AddEmployee.UseVisualStyleBackColor = true;
            this.AddEmployee.Click += new System.EventHandler(this.addEmployee_Click);
            // 
            // departmentComboBox
            // 
            this.departmentComboBox.FormattingEnabled = true;
            this.departmentComboBox.Location = new System.Drawing.Point(215, 221);
            this.departmentComboBox.Name = "departmentComboBox";
            this.departmentComboBox.Size = new System.Drawing.Size(121, 21);
            this.departmentComboBox.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(224, 205);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Department";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(212, 91);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Employee Surname";
            // 
            // employeeSurnameInput
            // 
            this.employeeSurnameInput.Location = new System.Drawing.Point(215, 115);
            this.employeeSurnameInput.Margin = new System.Windows.Forms.Padding(2);
            this.employeeSurnameInput.Name = "employeeSurnameInput";
            this.employeeSurnameInput.Size = new System.Drawing.Size(128, 20);
            this.employeeSurnameInput.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(212, 257);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Employee password";
            // 
            // employeePassword
            // 
            this.employeePassword.Location = new System.Drawing.Point(215, 272);
            this.employeePassword.Margin = new System.Windows.Forms.Padding(2);
            this.employeePassword.Name = "employeePassword";
            this.employeePassword.Size = new System.Drawing.Size(128, 20);
            this.employeePassword.TabIndex = 5;
            this.employeePassword.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(212, 155);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Employee Email";
            // 
            // employeeEmailInput
            // 
            this.employeeEmailInput.Location = new System.Drawing.Point(215, 179);
            this.employeeEmailInput.Margin = new System.Windows.Forms.Padding(2);
            this.employeeEmailInput.Name = "employeeEmailInput";
            this.employeeEmailInput.Size = new System.Drawing.Size(128, 20);
            this.employeeEmailInput.TabIndex = 3;
            // 
            // nameOfItemLabel
            // 
            this.nameOfItemLabel.AutoSize = true;
            this.nameOfItemLabel.Location = new System.Drawing.Point(212, 34);
            this.nameOfItemLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.nameOfItemLabel.Name = "nameOfItemLabel";
            this.nameOfItemLabel.Size = new System.Drawing.Size(101, 13);
            this.nameOfItemLabel.TabIndex = 2;
            this.nameOfItemLabel.Text = "Employee Firstname";
            // 
            // employeeFNameInput
            // 
            this.employeeFNameInput.Location = new System.Drawing.Point(215, 58);
            this.employeeFNameInput.Margin = new System.Windows.Forms.Padding(2);
            this.employeeFNameInput.Name = "employeeFNameInput";
            this.employeeFNameInput.Size = new System.Drawing.Size(128, 20);
            this.employeeFNameInput.TabIndex = 1;
            // 
            // addemployeeButton
            // 
            this.addemployeeButton.Enabled = false;
            this.addemployeeButton.Location = new System.Drawing.Point(251, 296);
            this.addemployeeButton.Margin = new System.Windows.Forms.Padding(2);
            this.addemployeeButton.Name = "addemployeeButton";
            this.addemployeeButton.Size = new System.Drawing.Size(50, 23);
            this.addemployeeButton.TabIndex = 0;
            this.addemployeeButton.Text = "Add";
            this.addemployeeButton.UseVisualStyleBackColor = true;
            this.addemployeeButton.Click += new System.EventHandler(this.addemployeeButton_Click);
            // 
            // displayEmployee
            // 
            this.displayEmployee.Controls.Add(this.dataGridView1);
            this.displayEmployee.Location = new System.Drawing.Point(4, 22);
            this.displayEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.displayEmployee.Name = "displayEmployee";
            this.displayEmployee.Padding = new System.Windows.Forms.Padding(2);
            this.displayEmployee.Size = new System.Drawing.Size(554, 360);
            this.displayEmployee.TabIndex = 1;
            this.displayEmployee.Text = "Display Employee";
            this.displayEmployee.UseVisualStyleBackColor = true;
            this.displayEmployee.Click += new System.EventHandler(this.displayEmployee_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Firstname,
            this.Surname,
            this.Email,
            this.Department,
            this.password});
            this.dataGridView1.Location = new System.Drawing.Point(3, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(551, 360);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            // 
            // updateEmployeeTab
            // 
            this.updateEmployeeTab.Controls.Add(this.label6);
            this.updateEmployeeTab.Controls.Add(this.employeeIDInput);
            this.updateEmployeeTab.Controls.Add(this.label5);
            this.updateEmployeeTab.Controls.Add(this.UpdateEmployeeName);
            this.updateEmployeeTab.Controls.Add(this.updateEmployeeButton);
            this.updateEmployeeTab.Location = new System.Drawing.Point(4, 22);
            this.updateEmployeeTab.Margin = new System.Windows.Forms.Padding(2);
            this.updateEmployeeTab.Name = "updateEmployeeTab";
            this.updateEmployeeTab.Padding = new System.Windows.Forms.Padding(2);
            this.updateEmployeeTab.Size = new System.Drawing.Size(554, 360);
            this.updateEmployeeTab.TabIndex = 2;
            this.updateEmployeeTab.Text = "Update Employee";
            this.updateEmployeeTab.UseVisualStyleBackColor = true;
            this.updateEmployeeTab.Click += new System.EventHandler(this.updateEmployee_Click);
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
            // employeeIDInput
            // 
            this.employeeIDInput.Location = new System.Drawing.Point(237, 32);
            this.employeeIDInput.Margin = new System.Windows.Forms.Padding(2);
            this.employeeIDInput.Name = "employeeIDInput";
            this.employeeIDInput.Size = new System.Drawing.Size(60, 20);
            this.employeeIDInput.TabIndex = 22;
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
            // UpdateEmployeeName
            // 
            this.UpdateEmployeeName.Location = new System.Drawing.Point(205, 158);
            this.UpdateEmployeeName.Margin = new System.Windows.Forms.Padding(2);
            this.UpdateEmployeeName.Name = "UpdateEmployeeName";
            this.UpdateEmployeeName.Size = new System.Drawing.Size(128, 20);
            this.UpdateEmployeeName.TabIndex = 13;
            // 
            // updateEmployeeButton
            // 
            this.updateEmployeeButton.Location = new System.Drawing.Point(216, 321);
            this.updateEmployeeButton.Margin = new System.Windows.Forms.Padding(2);
            this.updateEmployeeButton.Name = "updateEmployeeButton";
            this.updateEmployeeButton.Size = new System.Drawing.Size(101, 37);
            this.updateEmployeeButton.TabIndex = 0;
            this.updateEmployeeButton.Text = "Update Asset";
            this.updateEmployeeButton.UseVisualStyleBackColor = true;
            // 
            // deleteEmployee
            // 
            this.deleteEmployee.Controls.Add(this.deleteEmployeeComboBox);
            this.deleteEmployee.Controls.Add(this.employeeIDLabel);
            this.deleteEmployee.Controls.Add(this.deleteButton);
            this.deleteEmployee.Controls.Add(this.idInput);
            this.deleteEmployee.Location = new System.Drawing.Point(4, 22);
            this.deleteEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.deleteEmployee.Name = "deleteEmployee";
            this.deleteEmployee.Size = new System.Drawing.Size(554, 360);
            this.deleteEmployee.TabIndex = 3;
            this.deleteEmployee.Text = "Delete Employee";
            this.deleteEmployee.UseVisualStyleBackColor = true;
            // 
            // employeeIDLabel
            // 
            this.employeeIDLabel.AutoSize = true;
            this.employeeIDLabel.Location = new System.Drawing.Point(173, 135);
            this.employeeIDLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.employeeIDLabel.Name = "employeeIDLabel";
            this.employeeIDLabel.Size = new System.Drawing.Size(96, 13);
            this.employeeIDLabel.TabIndex = 2;
            this.employeeIDLabel.Text = "Enter EMployee ID";
            // 
            // deleteButton
            // 
            this.deleteButton.Location = new System.Drawing.Point(158, 243);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(2);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(86, 37);
            this.deleteButton.TabIndex = 1;
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // idInput
            // 
            this.idInput.Location = new System.Drawing.Point(466, 145);
            this.idInput.Margin = new System.Windows.Forms.Padding(2);
            this.idInput.Name = "idInput";
            this.idInput.Size = new System.Drawing.Size(52, 20);
            this.idInput.TabIndex = 0;
            this.idInput.Text = "ID";
            this.idInput.Visible = false;
            // 
            // ID
            // 
            this.ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.Width = 43;
            // 
            // Firstname
            // 
            this.Firstname.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Firstname.HeaderText = "First name";
            this.Firstname.Name = "Firstname";
            this.Firstname.Width = 80;
            // 
            // Surname
            // 
            this.Surname.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Surname.HeaderText = "Surname";
            this.Surname.Name = "Surname";
            this.Surname.Width = 74;
            // 
            // Email
            // 
            this.Email.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Email.HeaderText = "Email";
            this.Email.Name = "Email";
            this.Email.Width = 57;
            // 
            // Department
            // 
            this.Department.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Department.HeaderText = "Dept";
            this.Department.Name = "Department";
            this.Department.Width = 36;
            // 
            // password
            // 
            this.password.HeaderText = "Password";
            this.password.Name = "password";
            // 
            // deleteEmployeeComboBox
            // 
            this.deleteEmployeeComboBox.FormattingEnabled = true;
            this.deleteEmployeeComboBox.Location = new System.Drawing.Point(158, 166);
            this.deleteEmployeeComboBox.Name = "deleteEmployeeComboBox";
            this.deleteEmployeeComboBox.Size = new System.Drawing.Size(121, 21);
            this.deleteEmployeeComboBox.TabIndex = 3;
            // 
            // EmployeePage
            // 
            this.ClientSize = new System.Drawing.Size(563, 388);
            this.Controls.Add(this.UpdateEmployee);
            this.Name = "EmployeePage";
            this.UpdateEmployee.ResumeLayout(false);
            this.AddEmployee.ResumeLayout(false);
            this.AddEmployee.PerformLayout();
            this.displayEmployee.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.updateEmployeeTab.ResumeLayout(false);
            this.updateEmployeeTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeeIDInput)).EndInit();
            this.deleteEmployee.ResumeLayout(false);
            this.deleteEmployee.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label nameOfItemLabel;
        private System.Windows.Forms.TextBox employeeFNameInput;
        private System.Windows.Forms.Button addemployeeButton;
        private System.Windows.Forms.TabPage displayAssets;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown employeeIDInput;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox UpdateEmployeeName;
        private System.Windows.Forms.Button updateEmployeeButton;
        //private System.Windows.Forms.TabPage deleteEmployee;
        private System.Windows.Forms.Label employeeIDLabel;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.TextBox idInput;
        private System.Windows.Forms.TabControl UpdateEmployee;
        private System.Windows.Forms.TabPage AddEmployee;
        private System.Windows.Forms.TabPage displayEmployee;
        private System.Windows.Forms.TabPage updateEmployeeTab;
        private System.Windows.Forms.TabPage deleteEmployee;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox employeeSurnameInput;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox employeePassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox employeeEmailInput;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox departmentComboBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Firstname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Surname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewComboBoxColumn Department;
        private System.Windows.Forms.DataGridViewTextBoxColumn password;
        private System.Windows.Forms.ComboBox deleteEmployeeComboBox;
    }
}