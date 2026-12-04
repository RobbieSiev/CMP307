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
            AddSoftware_Click(null, null);

            var assets = db.assets
    .Select(asset => new
    {
        Text = asset.name + " (" + asset.id + ")",
        Value = asset.id
    })
    .ToList();

            hardwareListBox.DataSource = null;
            hardwareListBox.DisplayMember = "Text";
            hardwareListBox.ValueMember = "Value";
            hardwareListBox.DataSource = assets;
        }

        private void SoftwarePageTab_SelectedIndexChanged(object sender, EventArgs e)
        {

            // select the tab
            // change page
            if (SoftwarePageTab.SelectedIndex == 0)
            {
                AddSoftware_Click(null, null);
            }
            else if (SoftwarePageTab.SelectedIndex == 1)
            {
                displaySoftware_Click(null, null);
            }

            else if (SoftwarePageTab.SelectedIndex == 2)
            {
                // updateSoftware_Click(null, null);
                // }
                // else if (softwarePageTab.SelectedIndex == 3) {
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
                    })
                    .ToList();

                deleteSoftwareComboBox.DataSource = null;
                deleteSoftwareComboBox.DisplayMember = "Text";
                deleteSoftwareComboBox.ValueMember = "Value";
                deleteSoftwareComboBox.DataSource = software;
            }
        }


        private void addSoftwareButton_Click(object sender, EventArgs e)
        {
            // add software to database
            try
            {
                var newSoftware = new software
                {
                    name = assetNameInput.Text.Trim(),
                    manufacturer = manufacturerInput.Text.Trim(),
                    version = versionInput.Text.Trim(),
                    operatingSystem = osInput.Text.Trim(),
                    hid = (int)hardwareListBox.SelectedValue
                };
                db.software.Add(newSoftware);
                db.SaveChanges();
                MessageBox.Show("Software added successfully!");
                // clear input fields
                assetNameInput.Clear();
                manufacturerInput.Clear();
                versionInput.Clear();
                osInput.Clear();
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


            UpdateAddButtonState();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void deleteButton_Click(object sender, EventArgs e)
        {

            var yesNo = MessageBox.Show("Are you sure you want to delete Software?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (yesNo == DialogResult.Yes)
            {
                try
                {
                    // get software id from combo box
                    int softwareId = (int)deleteSoftwareComboBox.SelectedValue;
                    var softwareToDelete = db.software.FirstOrDefault(a => a.id == softwareId);
                    if (softwareToDelete != null)
                    {
                        // delete software from database
                        db.software.Remove(softwareToDelete);
                        db.SaveChanges();
                        MessageBox.Show("Software deleted successfully!");
                        //idInput.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Software not found.");
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter a valid Software ID.");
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

        private readonly BindingList<Software> softwareList =
          new BindingList<Software>();

        private sealed class Software
        {
            // properties for the datagridview
            // Object orientated! in thick scottish accent
            public int id { get; set; }
            public string name { get; set; }
            public string manufacturer { get; set; }
            public string operatingSystem { get; set; }
            public string version { get; set; }
            public int hid { get; set; }

        }
        private void displaySoftware_Click(object sender, EventArgs e)
        {
            softwareList.Clear();

            foreach (var software in db.software.ToList())
            {
                // add software to the BindingList with trimmed values
                softwareList.Add(new Software
                {
                    id = software.id,
                    name = software.name.Trim(),
                    manufacturer = software.manufacturer.Trim(),
                    operatingSystem = software.operatingSystem.Trim(),
                    version = software.version.Trim(),  
                    hid = software.hid
                });
            }

            dataGridView1.AutoGenerateColumns = false;

            // set the DataPropertyName for each column to match the property names of the software class
            ID.DataPropertyName = nameof(software.id);
            Name.DataPropertyName = nameof(software.name);  
            Manufacturer.DataPropertyName = nameof(software.manufacturer);
            OperatingSystem.DataPropertyName = nameof(software.operatingSystem); 
            Version.DataPropertyName = nameof(software.version);
            HID.DataPropertyName = nameof(software.hid);


            // bind the BindingList to the DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = softwareList;

        }

        private void SoftwarePage_Load(object sender, EventArgs e)
        {

        }

        private void hardwareListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Input_TextChanged(object sender, EventArgs e)
        {
            UpdateAddButtonState();
        }

        private void HardwareListBox_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            UpdateAddButtonState();
        }

        private void UpdateAddButtonState()
        {
            bool hasInput =
                !string.IsNullOrWhiteSpace(assetNameInput.Text) &&
                !string.IsNullOrWhiteSpace(manufacturerInput.Text) &&
                !string.IsNullOrWhiteSpace(versionInput.Text) &&
                !string.IsNullOrWhiteSpace(osInput.Text);

            //addSoftwareButton.Enabled =
            //    hasInput && hardwareListBox.CheckedItems.Count > 0;
        }
    }
}
