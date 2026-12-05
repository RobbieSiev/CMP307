using System;
using System.Drawing.Text;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Asset_Tracking
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            dbEntities db = null;
            try
            {
                // check if db is accessable
                db = DatabaseConnection.CreateContext();
                
                if (!db.employees.Any())
                {
                    // Database is probably inaccessible
                    throw new Exception("Employee table is empty or inaccessible. Auth with firewall.\nIf table is actually empty, ignore");
                }

            }
            catch (Exception exception)
            {
                // database is definitely inaccessible, show error message and exit
                MessageBox.Show("Did you auth with firewall?\r\nNo Employees found in DB", "Firewall?", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                MessageBox.Show(
                    GetFullExceptionMessage(exception),
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            // show login form
            Application.Run(new LoginForm(db));
            // kill db when program closed
            db?.Dispose();
        }

        private static string GetFullExceptionMessage(Exception exception)
        {
            // Get all exception messages, including inner exceptions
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
