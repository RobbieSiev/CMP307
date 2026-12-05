using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Asset_Tracking
{
    public partial class SoftwarePage : Form
    {
        private readonly dbEntities db;
        //private readonly employee userLoggedIn;
        public SoftwarePage(dbEntities db)
        {
            this.db = db;
            InitializeComponent();
            // default to add software
            AddSoftware_Click(null, null);

        }
        /* Tabs at top of page */
        private void SoftwarePageTab_SelectedIndexChanged(object sender, EventArgs e)
        {

            // select the tab
            // change page
            if (SoftwarePageTab.SelectedIndex == 0)
            {
                // add software page
                AddSoftware_Click(null, null);
            }
            else if (SoftwarePageTab.SelectedIndex == 1)
            {
                // display software page
                displaySoftware_Click(null, null);
            }

            else if (SoftwarePageTab.SelectedIndex == 2)
            {
                // delete software page
                // list all software in combobox
                var software = db.software
                    .Select(software => new
                    {
                        software.name,
                        software.id
                    })
                    .ToList()
                    .Select(software => new
                    {
                        Text = $"{software.name} ({software.id})",
                        Value = software.id
                    }
                    )
                    .ToList();
                // bind to combo box
                deleteSoftwareComboBox.DataSource = null;
                deleteSoftwareComboBox.DisplayMember = "Text";
                deleteSoftwareComboBox.ValueMember = "Value";
                deleteSoftwareComboBox.DataSource = software;
            }
            else if (SoftwarePageTab.SelectedIndex == 3)
            {
                // display software linked to asset page
                softwareLinkedToAsset_Click(null, null);
            }
        }
        private sealed class HardwareOption
        {
            // properties for the checked list box on add asset page
            // each row in list box
            public string Text { get; set; }
            public int Value { get; set; }
            public int Date { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
        /* ADD SOFTWARE */
        private void addSoftwareButton_Click(object sender, EventArgs e)
        {

            // user wants to add a new software
            try
            {
                
                // validate input fields
                if (string.IsNullOrWhiteSpace(assetNameInput.Text) ||
                    string.IsNullOrWhiteSpace(manufacturerInput.Text) ||
                    string.IsNullOrWhiteSpace(versionInput.Text) ||
                    string.IsNullOrWhiteSpace(osInput.Text))
                {
                    MessageBox.Show("Please fill in all required fields.");
                    return;
                }
                // validate that at least one hardware asset is selected
                var selectedAssets = hardwareListBox.CheckedItems
                    .Cast<HardwareOption>()
                    .ToList();

                if (!selectedAssets.Any())
                {
                    MessageBox.Show("Please select at least one hardware asset.");
                    return;
                }
                // create new software object
                var newSoftware = new software
                {
                    name = assetNameInput.Text.Trim(),
                    manufacturer = manufacturerInput.Text.Trim(),
                    version = versionInput.Text.Trim(),
                    operatingSystem = osInput.Text.Trim()
                };

                // add new software to database and link to selected hardware assets
                using (var transaction = db.Database.BeginTransaction())
                {
                    // add software to transaction
                db.software.Add(newSoftware);
                //db.SaveChanges();
                // for each asset to be linked to software...
                    foreach (var selectedAsset in selectedAssets)
                    {
                        // add link in linking table (assetSoftware)
                        db.Database.ExecuteSqlCommand(
    @"
    INSERT INTO [CMP307].[assetSoftware]
        ([assetID], [softwareID], [date])
    VALUES
        (@assetID, @softwareID, @date)",
    new SqlParameter("@assetID", selectedAsset.Value),
    new SqlParameter("@softwareID", newSoftware.id),
    new SqlParameter("@date", DateTime.Today));
                    }
                    // commit transaction
                    transaction.Commit();
                }
                // save the changes
                db.SaveChanges();
                
                MessageBox.Show("Software added successfully!");
                // clear inputs
                assetNameInput.Clear();
                manufacturerInput.Clear();
                versionInput.Clear();
                osInput.Clear();
                
                // uncheck all assets
                for (var index = 0; index < hardwareListBox.Items.Count; index++)
                {
                    hardwareListBox.SetItemChecked(index, false);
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
                    "Error Adding Software",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddSoftware_Click(object sender, EventArgs e)
        {
            // select all assets and load them into asset picker on add software page
            // select all assets
            var assets = db.assets
                .Select(asset => new
                {
                    Name = asset.name,
                    Id = asset.id
                })
                .ToList()
                .Select(asset => new HardwareOption
                {
                    // create a row in asset picker
                    Text = $"{(asset.Name ?? string.Empty).Trim()} ({asset.Id})",
                    Value = asset.Id
                })
                .ToList();

            // bind assts to list box
            hardwareListBox.DataSource = null;
            hardwareListBox.DisplayMember = nameof(HardwareOption.Text);
            hardwareListBox.ValueMember = nameof(HardwareOption.Value);
            hardwareListBox.DataSource = assets;
            // get os and version from pc and load into inputs
            // wrongly assumes Windows NT 
            //osInput.Text= Environment.OSVersion.ToString();
            //versionInput.Text = Environment.OSVersion.Version.ToString();
            osInput.Text = getOSVersion(); 
            versionInput.Text = getOSVersionVersion();
            // enable/disable add button
            UpdateAddButtonState();
        }
        private void hardwareListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAddButtonState();
        }
        private string getOSVersion()
        {
            string r = "";
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem"))
            {
                ManagementObjectCollection information = searcher.Get();
                if (information != null)
                {
                    foreach (ManagementObject obj in information)
                    {
                        r = obj["Caption"].ToString() + " - " + obj["OSArchitecture"].ToString();
                    }
                }
                r = r.Replace("NT 5.1.2600", "XP");
                r = r.Replace("NT 5.2.3790", "Server 2003");
                //MessageBox.Show(r);
            }
            return r;
        }
        private string getOSVersionVersion()
        {
            // get update number from registry
            string r = "";
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem"))
            {
                ManagementObjectCollection information = searcher.Get();
                if (information != null)
                {
                    foreach (ManagementObject obj in information)
                    {
                        r = obj["Version"].ToString();
                    }
                }
            }
            return r;
        }

        private void UpdateAddButtonState()
        {
            bool hasInput =
                !string.IsNullOrWhiteSpace(assetNameInput.Text) &&
                !string.IsNullOrWhiteSpace(manufacturerInput.Text) &&
                !string.IsNullOrWhiteSpace(versionInput.Text) &&
                !string.IsNullOrWhiteSpace(osInput.Text) &&
                hardwareListBox.CheckedItems.Count > 0;

            addSoftwareButton.Enabled = hasInput;
        }

        private void assetNameInput_TextChanged(object sender, EventArgs e)
        {
            UpdateAddButtonState();
        }
        /* END Add Software */

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        /* Delete Software */
        private void deleteButton_Click(object sender, EventArgs e)
        {
            // delete a software

            // check if software is used on asset(s)
            var yesNo = DialogResult.None;
            var assetsLinkedToSoftware = db.assetSoftwares
                .Where(link => link.softwareID == (int)deleteSoftwareComboBox.SelectedValue)
                .ToList();
            if (assetsLinkedToSoftware.Any())
            {
                // if asset(s) are linked, ask user if they want to remove them from the linking table
                yesNo = MessageBox.Show("Software is linked to one or more assets.\r\nDo you want to remove the links to the assets?", "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (yesNo == DialogResult.No)
                    // if no, cannot delete software (referential integrity)
                    return;
            }
            // if no assets linked or user responded yes,
            // double-check they want to delete software
            yesNo = MessageBox.Show("Are you sure you want to delete Software?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (yesNo == DialogResult.Yes)
            {
                try
                {
                    // remove (any) links to assets before deleting software
                    foreach (var link in assetsLinkedToSoftware)
                    {
                        db.assetSoftwares.Remove(link);
                    }


                    // get software id from combo box
                    int softwareId = (int)deleteSoftwareComboBox.SelectedValue;
                    // get the software to delete
                    var softwareToDelete = db.software.FirstOrDefault(a => a.id == softwareId);
                    if (softwareToDelete != null)
                    {
                        // delete software from database
                        db.software.Remove(softwareToDelete);
                        db.SaveChanges();
                        MessageBox.Show("Software deleted successfully!");

                        // reload page so software is removed from picker
                        SoftwarePageTab_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        // already deleted?
                        MessageBox.Show("Software not found.");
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
                        "Error Deleting Software",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }


        }
        /* END delete software */

        /* MISC */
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

        /* Display Software*/

        // create a list that is binded to datagridview
        private readonly BindingList<Software> softwareList =
          new BindingList<Software>();

        private sealed class Software
        {
            // each row of datagridview
            // has a software made up of these properties

            public int id { get; set; }
            public string name { get; set; }
            public string manufacturer { get; set; }
            public string operatingSystem { get; set; }
            public string version { get; set; }
            public string devices { get; set; }
        }
        private void displaySoftware_Click(object sender, EventArgs e)
        {
            // user has pressed display software tab


            softwareList.Clear();

            // get all software and the assets using them
            var assetsBySoftwareId = db.assetSoftwares
                .Include(link => link.asset)
                .AsNoTracking()
                .ToList()
                .ToLookup(link => link.softwareID);
            // create rows for displaying
            var softwareRows = db.software
                .AsNoTracking()
                .ToList()
                .Select(currentSoftware =>
                {
                    // get all assets using the software
                    var linkedAssets = assetsBySoftwareId[currentSoftware.id]
                        .Where(link => link.asset != null)
                        .Select(link => link.asset.name)
                        .Where(assetName => !string.IsNullOrWhiteSpace(assetName))
                        .Select(assetName => assetName.Trim())
                        .Distinct()
                        .OrderBy(assetName => assetName)
                        .ToList();
                    
                    // create a row for the datagridview
                    return new Software
                    {
                        // row in grid view
                        id = currentSoftware.id,
                        name = (currentSoftware.name ?? string.Empty).Trim(),
                        manufacturer = (currentSoftware.manufacturer ?? string.Empty).Trim(),
                        version = (currentSoftware.version ?? string.Empty).Trim(),
                        operatingSystem = (currentSoftware.operatingSystem ?? string.Empty).Trim(),
                        devices = string.Join(", ", linkedAssets)
                    };
                })
                .ToList();

            foreach (var software in softwareRows)
            {
                // add each software to the list of them
                softwareList.Add(software);
            }

            dataGridView1.AutoGenerateColumns = false;

            ID.DataPropertyName = nameof(Software.id);
            softwareName.DataPropertyName = nameof(Software.name);
            Manufacturer.DataPropertyName = nameof(Software.manufacturer);
            Version.DataPropertyName = nameof(Software.version);
            OperatingSystem.DataPropertyName = nameof(Software.operatingSystem);

            HID.HeaderText = "Devices Using Software";
            HID.DataPropertyName = nameof(Software.devices);
            // bind to datagridview
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = softwareList;
        }
        /* END display Software */

        private void SoftwarePage_Load(object sender, EventArgs e)
        {

        }



        /* Display Software linked to asset */
        private void softwareLinkedToAsset_Click(object sender, EventArgs e)
        {
            // get all softwares
            var softwares = db.software
                .AsNoTracking()
                .ToList();
            // get all assets
            var assets = db.assets
                .AsNoTracking()
                .ToDictionary(currentAsset => currentAsset.id);
            // get all links between them
            var links = db.assetSoftwares
                .AsNoTracking()
                .ToList();
            // create a list of rows where...
            var rows = softwares
                .SelectMany(currentSoftware =>
                {
                    // each software/asset link is added
                    var softwareLinks = links
                        .Where(link => link.softwareID == currentSoftware.id)
                        .ToList();

                    if (!softwareLinks.Any())
                    {
                        // if no links exist, (i.e an unused software) 
                        // create a row with only software information
                        return new[]
                        {
                            new SoftwareAssetRow
                            {
                                SoftwareId = currentSoftware.id,
                                SoftwareName = currentSoftware.name,
                                Manufacturer = currentSoftware.manufacturer,
                                Version = currentSoftware.version,
                                OperatingSystem = currentSoftware.operatingSystem
                            }
                        };
                    }
                    // software is used
                    // return software & asset using it
                    return softwareLinks
                        .Where(link => assets.ContainsKey(link.assetID))
                        .Select(link =>
                        {
                            var currentAsset = assets[link.assetID];

                            return new SoftwareAssetRow
                            {
                                // row in software/asset view
                                SoftwareId = currentSoftware.id,
                                SoftwareName = currentSoftware.name,
                                Manufacturer = currentSoftware.manufacturer,
                                Version = currentSoftware.version,
                                OperatingSystem = currentSoftware.operatingSystem,
                                AssetId = currentAsset.id,
                                AssetName = currentAsset.name,
                                InstalledDate = link.date
                            };
                        });
                })
                // sort by software then asset
                .OrderBy(row => row.SoftwareName)
                .ThenBy(row => row.AssetName)
                .ToList();

            // bind to datasource
            dataGridView2.AutoGenerateColumns = true;
            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = rows;
            dataGridView2.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private sealed class SoftwareAssetRow
        {
            // software/asset row in datagridview
            public int SoftwareId { get; set; }
            public string SoftwareName { get; set; }
            public string Manufacturer { get; set; }
            public string Version { get; set; }
            public string OperatingSystem { get; set; }
            public int? AssetId { get; set; }
            public string AssetName { get; set; }
            public DateTime? InstalledDate { get; set; }
        }
        /* END display software linked with asset */
    }
}
