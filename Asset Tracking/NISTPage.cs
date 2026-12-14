using System;
using System.ComponentModel;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asset_Tracking
{
    public partial class NISTPage : Form
    {
        // create a instance of HttpClient for getting vulneerabilities
        private static readonly HttpClient HttpClient = new HttpClient();

        // make a list of vulnerabilities to bind to the datagridview thing
        private readonly BindingList<VulnerabilityRow> vulnerabilities =
            new BindingList<VulnerabilityRow>();
        public NISTPage()
        {
            // FORM
            InitializeComponent();

            // set up the datagridview to bind to the vulnerabilities list
            dataGridView1.AutoGenerateColumns = false;

            cveid.DataPropertyName = nameof(VulnerabilityRow.Cve);
            Date.DataPropertyName = nameof(VulnerabilityRow.PublishedDate);
            Severity.DataPropertyName = nameof(VulnerabilityRow.Severity);
            desctiption.DataPropertyName = nameof(VulnerabilityRow.Description);
            link.DataPropertyName = nameof(VulnerabilityRow.ReferenceUrl);

            // bind vulnerabilities to the datagridview
            dataGridView1.DataSource = vulnerabilities;
        }
        private sealed class VulnerabilityRow
        {
            // properties for the datagridview
            // each row in table is one of these
            public string Cve { get; set; }
            public string PublishedDate { get; set; }
            public string Severity { get; set; } 
            public string Description { get; set; }
            public string ReferenceUrl { get; set; }
        }
        private async void checkButton_Click(object sender, EventArgs e)
        {
            // load cves for user input
            // Button clicked
            string input = softwareInput.Text.Trim();

            // check if the input is empty, if it is, show a message box and return
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show(
                    "Please enter a search term.",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            // url for keyword search api
            string url =
                "https://services.nvd.nist.gov/rest/json/cves/2.0?keywordSearch=" +
                Uri.EscapeDataString(input);

            try
            {
                // make a get request to the NIST API
                using (HttpResponseMessage response = await HttpClient.GetAsync(url))
                {
                    // disable button
                    checkButton.Enabled = false;


                    response.EnsureSuccessStatusCode();

                    // read as json
                    string json = await response.Content.ReadAsStringAsync();
                    JsonElement data = JsonSerializer.Deserialize<JsonElement>(json);

                    vulnerabilities.Clear();

                    // if no data, return
                    if (!data.TryGetProperty(
                        "vulnerabilities",
                        out JsonElement vulnerabilityResults))
                    {
                        return;
                    }
                    // for each vulnerability
                    foreach (JsonElement vulnerability in vulnerabilityResults.EnumerateArray())
                    {
                        // get the properties from the vulnerability
                        JsonElement cve = vulnerability.GetProperty("cve");

                        string severity = GetSeverity(cve);
                        if (severity != "HIGH" && severity != "CRITICAL" && severity != "unknown")
                        //if (severity != "HIGH" && severity != "MEDIUM" && severity !="unknown")
                        {
                            // ignore low severitiy
                            continue;
                        }
                        string publishedDate = GetPublishedDate(cve);
                        string description = GetDescription(cve);
                        string referenceUrl = GetReferenceUrl(cve);
                        // add the vulnerability to the list
                        vulnerabilities.Add(new VulnerabilityRow
                        {
                            Cve = cve.GetProperty("id").GetString(),
                            PublishedDate = publishedDate,
                            Severity = severity,
                            Description = description,
                            ReferenceUrl = referenceUrl
                        });
                    }
                    // show message with no. of vulnerabilities found
                    MessageBox.Show(
                        $"Found {vulnerabilities.Count} vulnerabilities.",
                        "NIST Results",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    wait(10000);
                    checkButton.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                // no results/error
                MessageBox.Show(
                    $"Unable to retrieve NIST data: {ex.Message}",
                    "Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                checkButton.Enabled = true;
            }
        }
        public void wait(int milliseconds)
        {
            // set a timer
            // https://stackoverflow.com/questions/10458118/wait-one-second-in-running-program
            var timer1 = new System.Windows.Forms.Timer();
            if (milliseconds == 0 || milliseconds < 0) return;

            // Console.WriteLine("start wait timer");
            timer1.Interval = milliseconds;
            timer1.Enabled = true;
            timer1.Start();

            timer1.Tick += (s, e) =>
            {
                timer1.Enabled = false;
                timer1.Stop();
                // Console.WriteLine("stop wait timer");
            };

            while (timer1.Enabled)
            {
                Application.DoEvents();
            }
        }
        private static string GetSeverity(JsonElement cve)
        {
            // check if cve has metrics
            if (!cve.TryGetProperty("metrics", out JsonElement metrics))
            {
                return "Unknown";
            }
            // for each metric
            foreach (JsonProperty metric in metrics.EnumerateObject())
            {
                // check if metric = array and has >0 elements
                if (metric.Value.ValueKind != JsonValueKind.Array ||
                    metric.Value.GetArrayLength() == 0)
                {
                    continue;
                }

                JsonElement firstMetric = metric.Value[0];
                // check if first metric has cvssData and baseSeverity
                if (firstMetric.TryGetProperty(
                    "cvssData",
                    out JsonElement cvssData) &&
                    cvssData.TryGetProperty(
                        "baseSeverity",
                        out JsonElement cvssSeverity))
                {
                    return cvssSeverity.GetString() ?? "Unknown";
                }
                // check if first metric has baseSeverity
                if (firstMetric.TryGetProperty(
                    "baseSeverity",
                    out JsonElement severity))
                {
                    return severity.GetString() ?? "Unknown";
                }
            }

            return "Unknown";
        }

        private static string GetPublishedDate(JsonElement cve)
        {
            // check if cve has published date
            if (!cve.TryGetProperty(
                "published",
                out JsonElement published))
            {
                return "Unknown";
            }
            // try to parse the published date
            if (DateTime.TryParse(
                published.GetString(),
                out DateTime publishedDate))
            {
                return publishedDate.ToString("dd/MM/yyyy");
            }

            return "Unknown";
        }

        private static string GetDescription(JsonElement cve)
        {
            //  check if cve has descriptions and if it has >0 elements
            if (cve.TryGetProperty(
                "descriptions",
                out JsonElement descriptions) &&
                descriptions.ValueKind == JsonValueKind.Array &&
                descriptions.GetArrayLength() > 0 &&
                descriptions[0].TryGetProperty(
                    "value",
                    out JsonElement description))
            {
                return description.GetString() ?? "No description available";
            }

            return "No description available";
        }

        private static string GetReferenceUrl(JsonElement cve)
        {
            // check if cve has references and if it has >0 elements
            if (cve.TryGetProperty(
                "references",
                out JsonElement references) &&
                references.ValueKind == JsonValueKind.Array &&
                references.GetArrayLength() > 0 &&
                references[0].TryGetProperty(
                    "url",
                    out JsonElement referenceUrl))
            {
                return referenceUrl.GetString() ?? "No reference available";
            }

            return "No reference available";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // clickable link
            // https://stackoverflow.com/questions/9984718/datagridview-using-a-datatable-with-a-column-href-link
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewLinkCell)
            {
                System.Diagnostics.Process.Start(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value as string);
            }
        }
    }
}
