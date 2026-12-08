using System;
using System.Linq;
using System.Windows.Forms;
using BCrypt.Net;

namespace Asset_Tracking
{
    public partial class LoginForm : Form
    {
        private readonly dbEntities db;
        public LoginForm(dbEntities db)
        {
            this.db = db;
            InitializeComponent();

            emailInput.MaxLength = 64;
            PasswordInput.MaxLength = 64;
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            // LOGIN BUTTON
            // CHeck user has inputted username and password
            if (string.IsNullOrWhiteSpace(emailInput.Text) || string.IsNullOrWhiteSpace(PasswordInput.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Check if the user exists in the database
            var password = PasswordInput.Text.Trim();
            var userLoggedIn = db.employees.FirstOrDefault(u => u.email == emailInput.Text.Trim());

            // check if user exists and password is correct
            if (userLoggedIn != null &&
                BCrypt.Net.BCrypt.Verify(password, userLoggedIn.passwordHash.Trim())
            )
            {
                // login successful, open MainPage
                var mainPage = new MainPage(db, userLoggedIn);
                mainPage.FormClosed += ChildForm_FormClosed;
                mainPage.Show();
                PasswordInput.Clear();
                Hide();

            }
            else
            {
                PasswordInput.Clear();
                // login failed, show error message
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // show this one
            Show();
        }
    }
}
