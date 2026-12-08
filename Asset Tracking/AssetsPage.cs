using System;
using System.ComponentModel;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.LinkLabel;

namespace Asset_Tracking
{
    public partial class AssetsPage : Form
    {
        private readonly dbEntities db;
        private readonly employee userLoggedIn;

        public AssetsPage(dbEntities db, employee userLoggedIn)
        {
            // Form opened
            InitializeComponent();
            // use existing db
            this.db = db;
            this.userLoggedIn = userLoggedIn;
            // set limits for text boxes to match database limits
            assetNameInput.MaxLength = 32;
            manufacturerInput.MaxLength = 64;
            typeInput.MaxLength = 32;
            modelInput.MaxLength = 64;
            ipInput.MaxLength = 16;
            notesBox.MaxLength = 255;
            purchaseDatePicker.Value = DateTime.Now;


            // load add page by default
            addAssetTab_Click(null, null);
        }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // select the tab
            // change page
            if (AssetPageTab.SelectedIndex == 0)
            {
                addAssetTab_Click(null, null);
            }
            else if (AssetPageTab.SelectedIndex == 1)
            {
                displayAssets_Click(null, null);
            }

            else if (AssetPageTab.SelectedIndex == 2)
            {
                deleteAssetPage(null, null);
            }
        }
        /* ADD ASSET PAGE */
        private void addAssetButton_Click(object sender, EventArgs e)
        {
            /* 
             ADD ASSET BUTTON
             */
            // Check if all fields are valid
            if (string.IsNullOrWhiteSpace(assetNameInput.Text) || string.IsNullOrWhiteSpace(manufacturerInput.Text) || string.IsNullOrWhiteSpace(modelInput.Text) || string.IsNullOrWhiteSpace(ipInput.Text) || string.IsNullOrWhiteSpace(typeInput.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            if (dateCheckbox.Checked && purchaseDatePicker.Value > DateTime.Now)
            {
                // if checkbox ticked and date is in the future, show error
                MessageBox.Show("Purchase date cannot be in the future.");
                return;
            }

            if (string.IsNullOrWhiteSpace(notesBox.Text))
            {
                // check if user ok with empty message box
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to add this asset without any notes?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }
            }

            try
            {
                addAssetButton.Enabled = false;
                // gets eid from employeePicker in not nice way
                // (gets int before \t)
                int eid = int.Parse(employeeComboBox.SelectedItem.ToString().Split('\t')[0]);
                // checks if purchase date is used and if its valid
                DateTime? purchaseDate = dateCheckbox.Checked ? purchaseDatePicker.Value : (DateTime?)null;
                asset newAsset = new asset
                {
                    name = assetNameInput.Text.Trim(),
                    model = modelInput.Text.Trim(),
                    manufacturer = manufacturerInput.Text.Trim(),
                    type = typeInput.Text.Trim(),
                    purchaseDate = purchaseDate,
                    IP = ipInput.Text.Trim(),
                    notes = notesBox.Text.Trim(),
                    eid = eid
                };
                // add asset to db
                db.assets.Add(newAsset);
                db.SaveChanges();

                MessageBox.Show("Asset added successfully!");
                // clear form
                assetNameInput.Clear();
                purchaseDatePicker.Value = DateTime.Now;
                notesBox.Clear();
                addAssetButton.Enabled = false;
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
            catch (DbEntityValidationException validationException)
            {
                // If database rejects values (usually because of data constraint mismatch) 
                // show error message given by db

                // e.g if the database has maxlength of 32 and e.f. has 16
                // you'll get this error and need to regenerate e.f. model

                var errorMessages = validationException.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                MessageBox.Show(
                    string.Join(Environment.NewLine, errorMessages),
                    "DB Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception exception)
            {
                // some other exception
                MessageBox.Show(
                    GetFullExceptionMessage(exception),
                    "Error Adding Asset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // enable asset button if data isn't clear and still valid
                // disable asset button if data was saved and form now cleared
                enableAddAssetButton();
            }
        }



        private void addAssetTab_Click(object sender, EventArgs e)
        {
            // change tab
            // load all employees to employee combo box
            employeeComboBox.Items.Clear();
            if (userLoggedIn.dept != "IT")
            {
                // if user is not admin, only show their own name in the combo box
                employeeComboBox.Items.Add(
                    userLoggedIn.eid + "\t" +
                    userLoggedIn.fname.Trim() + " " +
                    userLoggedIn.lname.Trim());
                employeeComboBox.SelectedIndex = 0;
                employeeComboBox.Enabled = false;
                employeeComboBox.SelectedItem = userLoggedIn.eid + "\t" + userLoggedIn.fname.Trim() + " " + userLoggedIn.lname.Trim();
            }
            else
            {
                // if user is admin, show all employees in the combo box
                employeeComboBox.Enabled = true;

                var employees = db.employees
                    .ToList();

                foreach (var employee in employees)
                {
                    // add employee to combo box with id and name
                    employeeComboBox.Items.Add(
                        employee.eid + "\t" +
                        employee.fname.Trim() + " " +
                        employee.lname.Trim());
                }
            }
            assetNameInput.Text = GetSystemName();
            manufacturerInput.Text = GetSystemManufacturer();
            typeInput.Text = GetSystemType();
            modelInput.Text = GetSystemModel();
            ipInput.Text = GetLocalIPAddress();
            enableAddAssetButton();

        }
        private void enableAddAssetButton()
        {
            // checks to see if user has entered all required fields
            // if dateCheckbox ticked, check date is valid aswell
            addAssetButton.Enabled = !string.IsNullOrWhiteSpace(assetNameInput.Text) && !string.IsNullOrWhiteSpace(manufacturerInput.Text) && !string.IsNullOrWhiteSpace(modelInput.Text) && !string.IsNullOrWhiteSpace(ipInput.Text) && !string.IsNullOrWhiteSpace(typeInput.Text)
                //&& employeePicker.SelectedIndex >= 0 && employeePicker.SelectedItem != null
                && employeeComboBox.SelectedIndex >= 0 && employeeComboBox.SelectedItem != null
                && (!dateCheckbox.Checked || (purchaseDatePicker.Value != DateTime.MinValue
                && purchaseDatePicker.Value <= DateTime.Now));
        }
        private void purchaseDatePicker_ValueChanged(object sender, EventArgs e)
        {
            // see above
            enableAddAssetButton();
        }

        private void assetNameInput_TextChanged(object sender, EventArgs e)
        {
            // see above
            enableAddAssetButton();
        }

        private void employeePicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            // see above
            enableAddAssetButton();
        }

        private void dateCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            // enable/disable date picker on add asset page if checkbox ticked
            if (dateCheckbox.Checked)
            {
                purchaseDatePicker.Enabled = true;
            }
            else
            {
                purchaseDatePicker.Enabled = false;
            }
        }
        /* END Add assets */


        /* DISPLAY/UPDATE ASSETS*/
        private readonly BindingList<Asset> assetsList =
    new BindingList<Asset>();

        private sealed class Asset
        {
            // properties for the datagridview
            // each asset is displayed in a row
            public int id { get; set; }
            public string name { get; set; }
            public string model { get; set; }
            public string type { get; set; }
            public string manufacturer { get; set; }
            public string IP { get; set; }
            public int eid { get; set; }
# nullable enable
            public DateTime? purchaseDate { get; set; }
            public string? notes { get; set; }
        }

        private void displayAssets_Click(object sender, EventArgs e)
        {
            // get all employees and display them in combobox on datagrid
            if (userLoggedIn.dept != "IT")
            {
                // if user is not admin, only show their own name in the combo box
                Employee.DataSource = new[]
                {
                    new
                    {
                        eid = userLoggedIn.eid,
                        Name = $"{userLoggedIn.fname.Trim()} {userLoggedIn.lname.Trim()} ({userLoggedIn.eid})"
                    }
                }.ToList();
            }
            else
            {
                // if user is admin, show all employees in the combo box
                var employeeOptions = db.employees
                .ToList()
                .Select(employee => new
                {
                    eid = employee.eid,
                    Name = $"{employee.fname.Trim()} {employee.lname.Trim()} ({employee.eid})"
                })
                .ToList();
                Employee.DataSource = employeeOptions;
            }
            // bind the employee options to the Employee column in the DataGridView
            Employee.DisplayMember = "Name";
            Employee.ValueMember = "eid";
            Employee.DataPropertyName = nameof(Asset.eid);

            assetsList.Clear();

            foreach (var asset in db.assets.ToList())
            {
                // add asset to the BindingList with trimmed values
                if (userLoggedIn.dept != "IT" && asset.eid != userLoggedIn.eid)
                {
                    // do not show other employees assets if user is not admin
                    continue;
                }
                assetsList.Add(new Asset
                {
                    id = asset.id,
                    name = asset.name.Trim(),
                    model = asset.model.Trim(),
                    type = asset.type.Trim(),
                    manufacturer = asset.manufacturer.Trim(),
                    IP = asset.IP.Trim(),
                    eid = asset.eid,
                    purchaseDate = asset.purchaseDate,
                    notes = asset.notes?.Trim()
                });
            }

            dataGridView1.AutoGenerateColumns = false;

            // set the DataPropertyName for each column to match the property names of the Asset class
            ID.DataPropertyName = nameof(Asset.id);
            AssetName.DataPropertyName = nameof(Asset.name);
            Model.DataPropertyName = nameof(Asset.model);
            Manufacturer.DataPropertyName = nameof(Asset.manufacturer);
            IP.DataPropertyName = nameof(Asset.IP);
            Type.DataPropertyName = nameof(Asset.type);
            Employee.DataPropertyName = nameof(Asset.eid);
            PurchaseDate.DataPropertyName = nameof(Asset.purchaseDate);
            Notes.DataPropertyName = nameof(Asset.notes);

            // bind the BindingList to the DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = assetsList;
        }

        /* Update assets by editing cells in display grid */

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // UPDATE ASSETS when cells are edited
            if (e.RowIndex < 0)
            {
                return;
            }
            // if row has been changed 
            Asset editedAsset = dataGridView1.Rows[e.RowIndex].DataBoundItem as Asset;
            if (editedAsset == null)
            {
                return;
            }
            // select it in database
            asset databaseAsset = db.assets
                .SingleOrDefault(currentAsset => currentAsset.id == editedAsset.id);
            if (databaseAsset == null)
            {
                MessageBox.Show("The asset could not be found in the database.");
                return;
            }
            try
            {
                // go through each property of the row and set the db version equal to user version
                switch (dataGridView1.Columns[e.ColumnIndex].DataPropertyName)
                {
                    // set database version equal to version the user left on datagrid
                    case nameof(Asset.name):
                        databaseAsset.name = editedAsset.name.Trim();
                        break;
                    case nameof(Asset.model):
                        databaseAsset.model = editedAsset.model.Trim();
                        break;
                    case nameof(Asset.type):
                        databaseAsset.type = editedAsset.type.Trim();
                        break;
                    case nameof(Asset.manufacturer):
                        databaseAsset.manufacturer = editedAsset.manufacturer.Trim();
                        break;
                    case nameof(Asset.IP):
                        databaseAsset.IP = editedAsset.IP.Trim();
                        break;
                    case nameof(Asset.eid):
                        databaseAsset.eid = editedAsset.eid;
                        break;
                    case nameof(Asset.purchaseDate):
                        // date may be null
                        databaseAsset.purchaseDate = editedAsset.purchaseDate == null ?
                            null : editedAsset.purchaseDate;
                        break;
                    case nameof(Asset.notes):
                        // notes may be null
                        databaseAsset.notes = editedAsset.notes == null ?
                            null : editedAsset.notes.Trim();
                        break;
                }
                db.SaveChanges();
                MessageBox.Show(
                    "Asset updated successfully.",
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
                displayAssets_Click(null, null);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    GetFullExceptionMessage(exception),
                    "Error Updating Asset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                displayAssets_Click(null, null);
            }
        }
        /* END display/update page */


        /* DELETE ASSET PAGE */

        private void deleteAssetPage(object sender, EventArgs e)
        {
            deleteAssetComboBox.DataSource = null;
            if (userLoggedIn.dept != "IT")
            {
                // list only user's assets in delete combobox
                var assets = db.assets
                    .Where(asset => asset.eid == userLoggedIn.eid)
                    .Select(asset => new
                    {
                        asset.name,
                        asset.id
                    })
                    .ToList()
                    .Select(asset => new
                    {
                        Text = $"{asset.name} ({asset.id})",
                        Value = asset.id
                    })
                    .ToList();
                deleteAssetComboBox.DataSource = assets;
            }
            else
            {
                // list all assets in delete combobox
                var assets = db.assets
                    .Select(asset => new
                    {
                        asset.name,
                        asset.id,
                        asset.eid
                    })
                    .ToList()
                    .Select(asset => new
                    {
                        Text = $"{asset.name} ({asset.id}) [{asset.eid}]",
                        Value = asset.id
                    })
                    .ToList();
                deleteAssetComboBox.DataSource = assets;

            }
            deleteAssetComboBox.DisplayMember = "Text";
            deleteAssetComboBox.ValueMember = "Value";
        }

        private void deleteButton_click(object sender, EventArgs e)
        {
            // DLEETE SOftware
            // check if asset has software linked to it
            var yesNo = DialogResult.None;
            var softwareLinkedToAsset = db.assetSoftwares
                .Where(link => link.assetID == (int)deleteAssetComboBox.SelectedValue)
                .ToList();

            if (softwareLinkedToAsset.Any())
            {
                // There is software linked to asset, ask user if ok to delete links too
                yesNo = MessageBox.Show("Software is linked to this asset.\r\nDo you want to remove the links to the software?", "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (yesNo == DialogResult.No)
                    // cannot delete asset if links are not removed aswell
                    return;
            }
            // no software linked or user ok with deleting links
            // double check user ok with deletion
            yesNo = MessageBox.Show("Are you sure you want to delete Asset?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (yesNo == DialogResult.Yes)
            {
                try
                {
                    // get asset id from combo box
                    int assetId = (int)deleteAssetComboBox.SelectedValue;

                    // remove (any) links to software before deleting asset
                    foreach (var link in softwareLinkedToAsset)
                    {
                        db.assetSoftwares.Remove(link);
                    }

                    var assetToDelete = db.assets.FirstOrDefault(a => a.id == assetId);
                    if (assetToDelete != null)
                    {
                        // delete asset from database
                        db.assets.Remove(assetToDelete);
                        db.SaveChanges();
                        MessageBox.Show("Asset deleted successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Asset not found.");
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
                        "Error Deleting Asset",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        /* END DELETE ASSET */


        /* HARDWARE INFO */
        public static string GetSystemManufacturer()
        {
            // get system manufacturer using WMI (Windows Management Instrumentation)
            // https://learn.microsoft.com/en-us/dotnet/api/system.management.managementobjectsearcher.get?view=net-11.0-pp#system-management-managementobjectsearcher-get
            using (var searcher = new ManagementObjectSearcher("SELECT Manufacturer FROM Win32_ComputerSystem"))
            {
                foreach (var obj in searcher.Get())
                {
                    return obj["Manufacturer"].ToString();
                }
            }
            return "Unknown";
        }
        public static string GetSystemModel()
        {
            // get system model
            using (var searcher = new ManagementObjectSearcher("SELECT Model FROM Win32_ComputerSystem"))
            {
                foreach (var obj in searcher.Get())
                {
                    return obj["Model"].ToString();
                }
            }
            return "Unknown";
        }
        public static string GetSystemType()
        {
            // get system type
            using (var searcher = new ManagementObjectSearcher("SELECT SystemType FROM Win32_ComputerSystem"))
            {
                foreach (var obj in searcher.Get())
                {
                    return obj["SystemType"].ToString();
                }
            }
            return "Unknown";
        }
        public static string GetSystemName()
        {
            // get system name
            using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_ComputerSystem"))
            {
                foreach (var obj in searcher.Get())
                {
                    return obj["Name"].ToString();
                }
            }
            return "Unknown";
        }
        public static string GetLocalIPAddress()
        {
            // get all network interfaces and filter for active physical adapters with an IPv4 address
            // i.e actual ip
            // https://learn.microsoft.com/en-us/dotnet/api/system.net.networkinformation.networkinterface?view=net-10.0
            // and copilot unfortunately

            // get all ip's
            var preferredInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                // where an actual adapter and not bluetooth or loopback?
                .Where(networkInterface =>
                    networkInterface.OperationalStatus == OperationalStatus.Up &&
                    (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                     networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
                // get the property of the adapter
                .Select(networkInterface => new
                {
                    Interface = networkInterface,
                    Properties = networkInterface.GetIPProperties()
                })
                // check if the adapter is connected to a network 
                // by checking if it has a gateway thing
                .Where(networkInterface =>
                    networkInterface.Properties.GatewayAddresses.Any(gateway =>
                        gateway.Address.AddressFamily == AddressFamily.InterNetwork))
                // get the unicast addresses of the adapter idk what that is
                .SelectMany(networkInterface => networkInterface.Properties.UnicastAddresses)
                // make sure not localhost or link-local
                .Where(address =>
                    address.Address.AddressFamily == AddressFamily.InterNetwork &&
                    !IPAddress.IsLoopback(address.Address) &&
                    !address.Address.ToString().StartsWith("169.254."))
                // select the first one which is probably right
                .Select(address => address.Address.ToString())
                .FirstOrDefault();

            if (preferredInterfaces != null)
            {
                return preferredInterfaces;
            }

            throw new Exception("No active physical network adapter with an IPv4 address was found.");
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
    }
}
