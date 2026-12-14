using System;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;

// https://stackoverflow.com/questions/4742389/get-pc-system-information-on-a-windows-machine 
using System.Management;   
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace Asset_Tracking
{
    public partial class MainPage : Form
    {
        private readonly dbEntities db;
        private readonly employee userLoggedIn;

        public MainPage(dbEntities db, employee userLoggedIn)
        {
            InitializeComponent();
            // use existing db
            this.db = db;
            this.userLoggedIn = userLoggedIn;
            FormClosed += MainPage_FormClosed; 
            // access control on buttons based on user role
            if (userLoggedIn.dept == "IT")
            {
                // Admin can access all buttons
                AssetsButton.Enabled = true;
                employeeButton.Enabled = true;
                cveButon.Enabled = true;
            }
            else
            {
                // other role, disable all buttons
                AssetsButton.Enabled = true;
                employeeButton.Enabled = false;
                cveButon.Enabled = false;
            }
        }

        private void MainPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            // KILL IT
            //Application.Exit();

            // close and reopen login form
        }

        private void AssetsButton_Click(object sender, EventArgs e)
        {
            // Show aSSET PAGE
            var assetsForm = new AssetsPage(db, userLoggedIn);
            // When asset form closed, show this one
            assetsForm.FormClosed += ChildForm_FormClosed;
            assetsForm.Show();
            Hide();
        }

        private void employeeButton_Click(object sender, EventArgs e)
        {
            // Show Eployee Form
            var employeeForm = new EmployeePage(db, userLoggedIn);
            // When Employee FOrm closed, show this one
            employeeForm.FormClosed += ChildForm_FormClosed;
            employeeForm.Show();
            Hide();
        }

        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // show this one
            Show();
        }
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

        private void cveButon_Click(object sender, EventArgs e)
        {
            // load nist cve page
            // let user view other pages at same time
            //this.Hide();
            var nistPage = new NISTPage();
            nistPage.FormClosed += ChildForm_FormClosed;
            nistPage.Show();
        }

        private void editSoftwareButton_Click(object sender, EventArgs e)
        {
            // load software page
            var editSoftwareForm = new SoftwarePage(db, userLoggedIn);
            editSoftwareForm.FormClosed += ChildForm_FormClosed;
            editSoftwareForm.Show();
            Hide();


        }
    }
}
