using System;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows.Forms;

namespace Asset_Tracking
{
    public partial class AssetsPage : Form
    {
        private readonly dbEntities db;
        private readonly employee userLoggedIn;

        public AssetsPage(dbEntities db)
        {
            // Form opened
            InitializeComponent();
            // use existing db
            this.db = db;
            // set limits for text boxes to match database limits
            assetNameInput.MaxLength = 32;
            notesBox.MaxLength = 255;
            purchaseDatePicker.Value=DateTime.Now; 
            // load add page by default
            addAssetTab_Click(null, null);
        }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // select the tab
            // change page
            if (UpdateAsset.SelectedIndex == 0)
            {
                addAssetTab_Click(null, null);
            }
            else if (UpdateAsset.SelectedIndex == 1)
            {
                displayAssets_Click(null, null);
            }
            else if (UpdateAsset.SelectedIndex == 2)
            {
                updateAssets_Click(null, null);
            }
            else if (UpdateAsset.SelectedIndex == 3)
            {
                //deleteAssets_Click(null, null);
            }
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

        /* ADD ASSET PAGE */
        private void addAssetButton_Click(object sender, EventArgs e)
        {
            /* 
             ADD ASSET BUTTON
             */
            // Check if all fields are valid
            if (string.IsNullOrWhiteSpace(assetNameInput.Text))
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
                int eid = int.Parse(employeePicker.SelectedItem.ToString().Split('\t')[0]);
                // checks if purchase date is used and if its valid
                DateTime? purchaseDate = dateCheckbox.Checked ? purchaseDatePicker.Value : (DateTime?)null;
                asset newAsset = new asset
                {
                    name = assetNameInput.Text.Trim(),
                    purchaseDate = purchaseDate,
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
            // load all employees to employee picker
            employeePicker.Items.Clear();

            var employees = db.employees
                .ToList();

            foreach (var employee in employees)
            {
                // add employee to employee picker. "eid[tab]fname lname"
                employeePicker.Items.Add(
                    employee.eid + "\t" +
                    employee.fname.Trim() + " " +
                    employee.lname.Trim());
            }
        }
        private void enableAddAssetButton()
        {
            // checks to see if user has entered all required fields
            // if dateCheckbox ticked, check date is valid aswell
            addAssetButton.Enabled = !string.IsNullOrWhiteSpace(assetNameInput.Text)
                && employeePicker.SelectedIndex >= 0 && employeePicker.SelectedItem != null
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
        /* DISPLAY ASSETS*/
        private void displayAssets_Click(object sender, EventArgs e)
        {
            // DISPLAY ALL ASEETS IN TABLE
            // clear the table
            //displayListAssets.Items.Clear();
            assetTable.Controls.Clear();

            // Add headers to the table layout panel
            assetTable.Controls.Add(new Label
            {
                Text = "ID",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            assetTable.Controls.Add(new Label
            {
                Text = "Name",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            assetTable.Controls.Add(new Label
            {
                Text = "Employee",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            assetTable.Controls.Add(new Label
            {
                Text = "Purchase Date",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });
            assetTable.Controls.Add(new Label
            {
                Text = "Notes",
                AutoSize = true,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold),
                Margin = new Padding(5)
            });

            try
            {
                // get list of assets from db
                var assets = db.assets
                    .ToList();

                //displayListAssets.Items.Add("ID\tName\tEmployee\t\tPurchase Date\tNotes");
                foreach (var asset in assets)
                {
                    // display each asset in the table layout panel
                    assetTable.Controls.Add(new Label
                    {
                        Text = asset.id.ToString(),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    assetTable.Controls.Add(new Label
                    {
                        Text = asset.name.Trim(),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    assetTable.Controls.Add(new Label
                    {
                        // join fname and sname
                        Text = asset.employee.fname.Trim() + " " + asset.employee.lname.Trim(),
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    assetTable.Controls.Add(new Label
                    {
                        // purchase date or N/A if not set
                        Text = asset.purchaseDate?.ToString("dd/MM/yyyy") ?? "N/A",
                        AutoSize = true,
                        Margin = new Padding(5)
                    });
                    assetTable.Controls.Add(new Label
                    {
                        Text = asset.notes.Trim(),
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
                    "Error Adding Asset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }
        /* UPDATE ASSET PAGE */
        private void enableUpdateAssetButton()
        {
            // checks to see if user has entered all required fields
            // if dateCheckbox ticked, check date is valid aswell
            updateAssetButton.Enabled = !string.IsNullOrWhiteSpace(UpdateAssetName.Text)
                && UpdateAssetListBox.SelectedIndex >= 0 && UpdateAssetListBox.SelectedItem != null
                && (!updateDateTimeCheckBox.Checked || (updateAssetDateTimePicker.Value != DateTime.MinValue
                && updateAssetDateTimePicker.Value <= DateTime.Now));
        }
        private void UpdatedateCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            // enable/disable date picker on update asset page if checkbox ticked
            if (updateDateTimeCheckBox.Checked)
            {
                updateAssetDateTimePicker.Enabled = true;
            }
            else
            {
                updateAssetDateTimePicker.Enabled = false;
            }
        }

        private void updateAssets_Click(object sender, EventArgs e)
        {
            // disable inputs
            UpdateAssetName.Enabled = false;
            UpdateAssetListBox.Enabled = false;
            updateDateTimeCheckBox.Enabled = false;
            updateAssetButton.Enabled = false;
            updateAssetNotesInput.Enabled = false;
        }

        private void updateAssetButton_Click(object sender, EventArgs e)
        {
            // update asset in db
            // get data
            var assetId = (int)assetIDInput.Value;
            var assetToUpdate = db.assets.FirstOrDefault(a => a.id == assetId);
            if (assetToUpdate != null)
            {
                // set fields to existing value
                assetToUpdate.name = UpdateAssetName.Text.Trim();
                assetToUpdate.notes = updateAssetNotesInput.Text.Trim();
                assetToUpdate.eid = int.Parse(UpdateAssetListBox.SelectedItem.ToString().Split('\t')[0]);
                assetToUpdate.purchaseDate = updateDateTimeCheckBox.Checked ? updateAssetDateTimePicker.Value : (DateTime?)null;
                try
                {
                    db.SaveChanges();
                    MessageBox.Show("Asset updated successfully!");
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
                        "Error Updating Asset",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    enableUpdateAssetButton();
                }
            }
            else
            {
                MessageBox.Show("Asset not found.");
            }
        }


        private void assetIDInput_ValueChanged(object sender, EventArgs e)
        {
            // get asset id from numeric up down and check if it exists in db
            // load the asset data into the update page 
            int assetId = (int)assetIDInput.Value;
            var asset = db.assets.FirstOrDefault(a => a.id == assetId);
            if (asset != null)
            {
                // ENABLE INPUTS
                updateAssetButton.Enabled = true;
                updateDateTimeCheckBox.Enabled = true;
                updateAssetNotesInput.Enabled = true;
                UpdateAssetName.Enabled = true;
                UpdateAssetListBox.Enabled = true;

                //Console.Write("Asset found: " + asset.name);
                // populate fields with asset data
                UpdateAssetName.Text = asset.name;
                updateAssetNotesInput.Text = asset.notes;
                UpdateAssetListBox.Items.Clear();

                // load employee list into listbox and select the employee that owns the asset
                foreach (var employee in db.employees)
                {
                    UpdateAssetListBox.Items.Add(employee.eid + "\t" + employee.fname.Trim() + " " + employee.lname.Trim());
                }

                // select the employee that owns the asset in the listbox
                UpdateAssetListBox.SelectedItem = asset.eid + "\t" + asset.employee.fname.Trim() + " " + asset.employee.lname.Trim();
                if (asset.purchaseDate.HasValue)
                {
                    // purchase date set, use it
                    updateDateTimeCheckBox.Checked = true;
                    updateAssetDateTimePicker.Enabled = true;
                    updateAssetDateTimePicker.Value = asset.purchaseDate.Value;
                }
                else
                {
                    // no purchase date set, disable date picker
                    updateDateTimeCheckBox.Checked = false;
                    updateAssetDateTimePicker.Enabled = false;
                    updateAssetDateTimePicker.Value = DateTime.Now;
                }

            }
            else
            {
                //Console.Write("Asset not found");
                // clear fields if asset not found
                updateAssetButton.Enabled = false;
                updateDateTimeCheckBox.Enabled = false;
                updateAssetNotesInput.Enabled = false;
                UpdateAssetName.Enabled = false;




                UpdateAssetName.Clear();
                updateAssetNotesInput.Clear();
                UpdateAssetListBox.Items.Clear();
                UpdateAssetListBox.SelectedIndex = -1;
                updateAssetDateTimePicker.Value = DateTime.Now;
            }

        }
        /* DELETE ASSET PAGE */
        private void deleteButton_click(object sender, EventArgs e)
        {
            var yesNo = MessageBox.Show("Are you sure you want to delete Asset?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (yesNo == DialogResult.Yes)
            {
                try
                {
                    int assetId = int.Parse(idInput.Text.Trim());
                    var assetToDelete = db.assets.FirstOrDefault(a => a.id == assetId);
                    if (assetToDelete != null)
                    {
                        db.assets.Remove(assetToDelete);
                        db.SaveChanges();
                        MessageBox.Show("Asset deleted successfully!");
                        idInput.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Asset not found.");
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter a valid Asset ID.");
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
        /* MISC */

        private void updateAssetListBoxChanged(object sender, EventArgs e)
        {
            enableUpdateAssetButton ();
        }

        private void updateAssetNameInputChanged(object sender, EventArgs e)
        {
            enableUpdateAssetButton();

        }

   
        private void updatePurchaseDatePickerChanged(object sender, EventArgs e)
        {
            enableUpdateAssetButton();
        }
    }
}
