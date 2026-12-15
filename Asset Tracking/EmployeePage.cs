using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Asset_Tracking
{
    public partial class EmployeePage : Form
    {

        private readonly dbEntities db;
        private readonly employee userLoggedIn;
        public EmployeePage(dbEntities db, employee userLoggedIn)
        {
            this.db = db;
            this.userLoggedIn = userLoggedIn;
            InitializeComponent();

            // disable typing in comboboxes
            // https://stackoverflow.com/questions/5427067/c-sharp-stop-person-from-typing-in-option-in-drop-down-combo-box
            deleteEmployeeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            departmentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;



            // add employee default page
            addEmployee_Click(null, null);

        }

        /* TAB PICKER */
        private void UpdateEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            // select the tab
            // change page
            if (UpdateEmployee.SelectedIndex == 0)
            {
                // add employee
                addEmployee_Click(null, null);
            }
            else if (UpdateEmployee.SelectedIndex == 1)
            {
                // display/update employee
                displayEmployee_Click(null, null);
            }
            else if (UpdateEmployee.SelectedIndex == 2)
            {
                // delete employee
                // get a list of all employees
                var employee = db.employees.Select(employee =>
                new
                {
                    employee.fname,
                    employee.lname,
                    employee.eid
                }).ToList().Select(employee =>
                new
                {
                    // display fnam, lname and id in row of combobox
                    Text = $"{employee.fname} {employee.lname} ({employee.eid})",
                    Value = employee.eid
                }).ToList();
                // bind list to combobox
                deleteEmployeeComboBox.DataSource = null;
                deleteEmployeeComboBox.DisplayMember = "Text";
                deleteEmployeeComboBox.ValueMember = "Value";
                deleteEmployeeComboBox.DataSource = employee;
                //}
                //else if (UpdateEmployee.SelectedIndex == 3)
                //{
                //deleteEmployee_Click(null, null);
            }
        }
        /* ADD EMPLOYEE */
        private void addEmployee_Click(object sender, EventArgs e)
        {
            // load combobox for department selection
            departmentComboBox.Items.Clear();
            departmentComboBox.Items.Add("Finance");
            departmentComboBox.Items.Add("HR");
            departmentComboBox.Items.Add("Operations");
            departmentComboBox.Items.Add("Sales");
            departmentComboBox.Items.Add("IT");
        }
        private void addemployeeButton_Click(object sender, EventArgs e)
        {
            // ADD EMPLOYEE BUTTON
            // check fields have data
            if (string.IsNullOrWhiteSpace(employeeFNameInput.Text) || string.IsNullOrWhiteSpace(employeeSurnameInput.Text) || string.IsNullOrWhiteSpace(employeeEmailInput.Text) || string.IsNullOrWhiteSpace(employeePassword.Text) || departmentComboBox.SelectedIndex <0)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            // check valid email
            if (!employeeEmailInput.Text.Contains("@") || !employeeEmailInput.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // add employee to db
            try
            {
                // create new employee object
                var newEmployee = new employee
                {
                    fname = employeeFNameInput.Text.Trim(),
                    lname = employeeSurnameInput.Text.Trim(),
                    email = employeeEmailInput.Text.Trim(),
                    dept = departmentComboBox.SelectedItem.ToString(),
                    passwordHash = BCrypt.Net.BCrypt.HashPassword(employeePassword.Text.Trim())
                };
                db.employees.Add(newEmployee);
                db.SaveChanges();
                MessageBox.Show("Employee added successfully!");
                // clear inputs
                employeeFNameInput.Clear();
                employeeSurnameInput.Clear();
                employeeEmailInput.Clear();
                employeePassword.Clear();
            }
            catch (DbUpdateException dbException)
            {
                // something wrong with db
                MessageBox.Show(
                    GetFullExceptionMessage(dbException),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception exception)
            {
                // some other exception
                MessageBox.Show(
                    GetFullExceptionMessage(exception),
                    "Error Adding Employee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }
        /* END ADD EMPLOYEE */


        /* DISPLAY/UPDATE employee */
        private readonly BindingList<Employee> employeesList =
new BindingList<Employee>();

        private sealed class Employee
        {
            // properties for the datagridview
            // each employee row is one of these
            public int eid { get; set; }
            public string fname { get; set; }
            public string lname { get; set; }
            public string email { get; set; }
            public string dept { get; set; }
            public string passwordHash { get; set; }
        }
        private void displayEmployee_Click(object sender, EventArgs e)
        {
            // https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview?view=windowsdesktop-10.0
            // DISPLAY EMPLOYEES
            employeesList.Clear();


            // load dept comboboxes
            // allowed: Finance, HR, Operations, Sales, IT
            Department.DataSource = new List<string> { "Finance", "HR", "Operations", "Sales", "IT" };

            // for each employee
            foreach (var employee in db.employees.ToList())
            {
                // add to data grid
                employeesList.Add(new Employee
                {
                    eid = employee.eid,
                    fname = employee.fname.Trim(),
                    lname = employee.lname.Trim(),
                    email = employee.email.Trim(),
                    dept = employee.dept.Trim(),
                    passwordHash = "********"//employee.passwordHash.Trim()
                });
            }
            // bind to grid view
            dataGridView1.AutoGenerateColumns = false;

            ID.DataPropertyName = nameof(Employee.eid);
            Firstname.DataPropertyName = nameof(Employee.fname);
            Surname.DataPropertyName = nameof(Employee.lname);
            Email.DataPropertyName = nameof(Employee.email);
            Department.DataPropertyName = nameof(Employee.dept);
            password.DataPropertyName = nameof(Employee.passwordHash);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = employeesList;

        }
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
        // https://stackoverflow.com/a/66165046
        //https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview.updatecellvalue?view=windowsdesktop-10.0
            // UPDATE EMPLOYEE

            if (e.RowIndex < 0)
            {
                return;
            }
            // get row from grid
            Employee editedEmployee = dataGridView1.Rows[e.RowIndex].DataBoundItem as Employee;
            if (editedEmployee == null)
            {
                return;
            }
            // check fields have data
            if (string.IsNullOrWhiteSpace(editedEmployee.fname) || string.IsNullOrWhiteSpace(editedEmployee.lname) || string.IsNullOrWhiteSpace(editedEmployee.email) || string.IsNullOrWhiteSpace(editedEmployee.dept) || string.IsNullOrWhiteSpace(editedEmployee.passwordHash))
            {
                MessageBox.Show("Please fill in all fields.");
                displayEmployee_Click(null, null);
                return;
            }
            // select employee from database
            employee databaseEmployee = db.employees.SingleOrDefault(currentEmployee => currentEmployee.eid == editedEmployee.eid);
            if (databaseEmployee == null)
            {
                MessageBox.Show("The employee could not be found in the database.");
                return;
            }
            try
            {
                // loop through each property in grid and set db version to be equal
                switch (dataGridView1.Columns[e.ColumnIndex].DataPropertyName)
                {
                    case nameof(Employee.eid):
                        databaseEmployee.eid = editedEmployee.eid;
                        break;
                    case nameof(Employee.fname):
                        databaseEmployee.fname = editedEmployee.fname.Trim();
                        break;
                    case nameof(Employee.lname):
                        databaseEmployee.lname = editedEmployee.lname.Trim();
                        break;
                    case nameof(Employee.email):
                        databaseEmployee.email = editedEmployee.email.Trim();
                        break;
                    case nameof(Employee.dept):
                        databaseEmployee.dept = editedEmployee.dept;
                        break;
                    case nameof(Employee.passwordHash):
                        // Hash the password before saving it to the database
                        databaseEmployee.passwordHash = BCrypt.Net.BCrypt.HashPassword(editedEmployee.passwordHash.Trim());
                        break;
                }
                db.SaveChanges();
                MessageBox.Show(
                    "Employee updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (DbUpdateException dbException)
            {
                MessageBox.Show(
                    GetFullExceptionMessage(dbException),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                displayEmployee_Click(null, null);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    GetFullExceptionMessage(exception),
                    "Error Updating Employee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                displayEmployee_Click(null, null);
            }

        }
        /* END DISPLAY/UPDATE EMPLOYEE */
        /* DELETE EMPLOYEE */


        private void deleteButton_Click(object sender, EventArgs e)
        {
            // ask user if they are sure they want to delete an employee
            var yesNo = MessageBox.Show("Are you sure you want to delete Employee?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (yesNo == DialogResult.Yes)
            {
                try
                {
                    // get employee id from picker
                    int employeeId = (int)deleteEmployeeComboBox.SelectedValue;
                    // select employee
                    var employeeToDelete = db.employees.FirstOrDefault(a => a.eid == employeeId);
                    if (employeeToDelete != null)
                    {
                        // kill them
                        db.employees.Remove(employeeToDelete);
                        db.SaveChanges();
                        MessageBox.Show("Employee deleted successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Employee not found.");
                    }
                }
                catch (DbUpdateException dbException)
                {
                    MessageBox.Show(
                        GetFullExceptionMessage(dbException),
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(
                        GetFullExceptionMessage(exception),
                        "Error Deleting Employee",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        /* END DELETE EMPLOYEE */
        /* MISC */
        private static string GetFullExceptionMessage(Exception exception)
        {
            // https://stackoverflow.com/a/5929061
            // show full error messages and not just it's title.
            var messages = new System.Collections.Generic.List<string>();

            while (exception != null)
            {
                messages.Add(exception.Message);
                exception = exception.InnerException;
            }
            string error = string.Join(
                Environment.NewLine + Environment.NewLine,
                messages);

            Console.WriteLine(error);
            return error;
        }

    }
}
