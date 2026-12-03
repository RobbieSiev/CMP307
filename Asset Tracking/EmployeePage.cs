using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;

namespace Asset_Tracking
{
    public partial class EmployeePage : Form
    {

        private readonly dbEntities db;
        //private readonly employee userLoggedIn;
        public EmployeePage(dbEntities db)
        {
            this.db = db;
            InitializeComponent();
        }

        private static string GetFullExceptionMessage(Exception exception)
        {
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

        private void deleteButton_Click(object sender, EventArgs e)
        {

            var yesNo = MessageBox.Show("Are you sure you want to delete Employee?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (yesNo == DialogResult.Yes)
            {
                try
                {
                    int employeeId = int.Parse(idInput.Text.Trim());
                    var employeeToDelete = db.employees.FirstOrDefault(a => a.eid == employeeId);
                    if (employeeToDelete != null)
                    {
                        db.employees.Remove(employeeToDelete);
                        db.SaveChanges();
                        MessageBox.Show("Employee deleted successfully!");
                        idInput.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Employee not found.");
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter a valid Employee ID.");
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

        private void UpdateEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            // select the tab
            // change page
            if (UpdateEmployee.SelectedIndex == 0)
            {
                addEmployee_Click(null, null);
            }
            else if (UpdateEmployee.SelectedIndex == 1)
            {
                displayEmployee_Click(null, null);
            }
            else if (UpdateEmployee.SelectedIndex == 2)
            {
                updateEmployee_Click(null, null);
            }
            else if (UpdateEmployee.SelectedIndex == 3)
            {
                //deleteEmployee_Click(null, null);
            }
        }
        private void displayEmployee_Click(object sender, EventArgs e)
        {

            // DISPLAY ALL EMPLOYEES IN TABLE
            // clear the table
            //displayListEmployees.Items.Clear();
            employeeTable.Controls.Clear();

            // Add headers to the table layout panel
            employeeTable.Controls.Add(new Label
            {
                Text = "ID",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            employeeTable.Controls.Add(new Label
            {
                Text = "Name",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            employeeTable.Controls.Add(new Label
            {
                Text = "EMail",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            employeeTable.Controls.Add(new Label
            {
                Text = "Dept",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            employeeTable.Controls.Add(new Label
            {
                Text = "Assets",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });

            try
            {
                var employees = db.employees.ToList();

                //displayListAssets.Items.Add("ID\tName\tEmployee\t\tPurchase Date\tNotes");
                foreach (var employee in employees)
                {
                    // display each asset in the table layout panel
                    employeeTable.Controls.Add(new Label
                    {
                        Text = employee.eid.ToString(),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    employeeTable.Controls.Add(new Label
                    {
                        Text = employee.fname.Trim() + " " + employee.lname.Trim(),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    employeeTable.Controls.Add(new Label
                    {
                        // join fname and sname
                        Text = employee.email.Trim(),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    employeeTable.Controls.Add(new Label
                    {
                        // join fname and sname
                        Text = employee.dept.Trim(),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    employeeTable.Controls.Add(new Label
                    {
                        // display all assets assigned to the employee, separated by commas
                        Text = string.Join(", ", employee.assets.ToList().Select(a => a.name)),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                }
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

        private void addEmployee_Click(object sender, EventArgs e)
        {

        }

        private void updateEmployee_Click(object sender, EventArgs e)
        {

        }

        private void addemployeeButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(employeeFNameInput.Text) || string.IsNullOrWhiteSpace(employeeSurnameInput.Text) || string.IsNullOrWhiteSpace(employeeEmailInput.Text) || string.IsNullOrWhiteSpace(employeePassword.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (employeeEmailInput.Text.Contains("@") && employeeEmailInput.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // add employee to db
            try
            {
                var newEmployee = new employee
                {
                    fname = employeeFNameInput.Text.Trim(),
                    lname = employeeSurnameInput.Text.Trim(),
                    email = employeeEmailInput.Text.Trim(),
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
    }
}
