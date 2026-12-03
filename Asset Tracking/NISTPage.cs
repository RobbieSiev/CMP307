using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asset_Tracking
{
    public partial class NISTPage : Form
    {
        private static readonly HttpClient HttpClient = new HttpClient();

        public NISTPage()
        {
            InitializeComponent();
        }

        private async void checkButton_Click(object sender, EventArgs e)
        {
            string input = softwareInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show(
                    "Please enter a software name.",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            string url =
                "https://services.nvd.nist.gov/rest/json/cves/2.0?keywordSearch=" +
                Uri.EscapeDataString(input);

            try
            {
                using (HttpResponseMessage response = await HttpClient.GetAsync(url))
                {
                    response.EnsureSuccessStatusCode();

                    string json = await response.Content.ReadAsStringAsync();
                    JsonElement data = JsonSerializer.Deserialize<JsonElement>(json);

                    if (data.TryGetProperty("vulnerabilities", out JsonElement vulnerabilities))
                    {
                        MessageBox.Show(
                            $"Found {vulnerabilities.GetArrayLength()} vulnerabilities.",
                            "NIST Results",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // display vulnerablilities in a table


                        tableLayoutPanel1.Controls.Clear();

                        // Add headers to the table layout panel
                        tableLayoutPanel1.Controls.Add(new Label
                        {
                            Text = "CVE",
                            AutoSize = true,
                            Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                            Margin = new Padding(5)
                        });
                        tableLayoutPanel1.Controls.Add(new Label
                        {
                            Text = "Severity",
                            AutoSize = true,
                            Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                            Margin = new Padding(5)
                        });
                        tableLayoutPanel1.Controls.Add(new Label
                        {
                            Text = "Date",
                            AutoSize = true,
                            Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                            Margin = new Padding(5)
                        });
                        tableLayoutPanel1.Controls.Add(new Label
                        {
                            Text = "Details",
                            AutoSize = true,
                            Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                            Margin = new Padding(5)
                        });
                        tableLayoutPanel1.Controls.Add(new Label
                        {
                            Text = "Link",
                            AutoSize = true,
                            Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                            Margin = new Padding(5)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to retrieve NIST data: {ex.Message}",
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
