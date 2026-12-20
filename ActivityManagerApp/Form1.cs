using ActivityManagerApp.Models;
using ActivityManagerApp.DataAccess;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics.Eventing.Reader;
using System;
using ActivityManagerApp.DataAccess;


namespace ActivityManagerApp
{
    /// <summary>
    /// Represents the main application form for managing fitness and entertainment activities.
    /// Provides functionality to add, search, display and export activity records using CSV files.
    /// </summary>
    public partial class Form1 : Form
    {
        private FitnessCsvManager fitnessManager;
        private EntertainmentCsvManager entertainmentManager;

        /// <summary>
        /// Initializes the main application form, configures the user interface controls, and initialises the CSV managers.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            rdoFitness.Checked = true;
            UpdateActivityFieldsVisibility();

            dgvActivities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvActivities.ReadOnly = true;
            dgvActivities.AllowUserToAddRows = false;
            dgvActivities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvActivities.MultiSelect = false;
            dgvActivities.RowHeadersVisible = false;
            dgvActivities.DataBindingComplete += DgvActivities_DataBindingComplete;

            cmbSearchCondition.Items.Add("Before");
            cmbSearchCondition.Items.Add("On");
            cmbSearchCondition.Items.Add("After");

            cmbSearchCondition.SelectedIndex = 1;

            dtpSearchDate.Format = DateTimePickerFormat.Custom;
            dtpSearchDate.CustomFormat = "dd/MM/yyyy";

            string fitnessPath = Path.Combine(Application.StartupPath, "FitnessActivities.csv");

            string entertainmentPath = Path.Combine(Application.StartupPath, "EntertainmentActivities.csv");

            fitnessManager = new FitnessCsvManager(fitnessPath);
            entertainmentManager = new EntertainmentCsvManager(entertainmentPath);


            //Activities Type
            cmbActivityType.Items.Clear();
            cmbActivityType.Items.Add("All");
            cmbActivityType.Items.Add("Entertainment");
            cmbActivityType.Items.Add("Fitness");
            cmbActivityType.SelectedIndex = 0;
        }

        private void LoadActivities_Click(object sender, EventArgs e)
        {
            LoadActivitiesToGrid();
        }

        private void UpdateActivityFieldsVisibility()
        {
            bool isFitness = rdoFitness.Checked;

            txtLocation.Visible = isFitness;
            txtMinParticipants.Visible = !isFitness;
        }

        private void ActivityType_CheckedChanged(object sender, EventArgs e)
        {
            UpdateActivityFieldsVisibility();
        }

        private void AddActivity_Click(object sender, EventArgs e)
        {
            try
            {
                string title = txtTitle.Text.Trim();

                if (string.IsNullOrWhiteSpace(title) || title.Length < 3)
                {
                    MessageBox.Show("Please enter a title with at least 3 characters.");
                    return;
                }

                if (!decimal.TryParse(txtCost.Text, out decimal cost) || cost < 0)
                {
                    MessageBox.Show("Please enter a valid cost of 0 or greater.");
                    return;
                }

                DateTime dateTime = dtpAddActivityDateTime.Value;

                ActivityDatabaseManager manager = new ActivityDatabaseManager();

                if (rdoFitness.Checked)
                {
                    string location = txtLocation.Text.Trim();

                    if (string.IsNullOrWhiteSpace(location))
                    {
                        MessageBox.Show("Please enter a location.");
                        return;
                    }

                    FitnessActivity activity = new FitnessActivity
                    {
                        DateStartTime = dateTime,
                        Title = title,
                        Cost = cost,
                        Location = location
                    };

                    manager.AddFitnessActivity(activity);
                }
                else
                {
                    if (!int.TryParse(txtMinParticipants.Text, out int minParticipants)
                        || minParticipants < 2)
                    {
                        MessageBox.Show("Minimum participants must be 2 or greater.");
                        return;
                    }

                    EntertainmentActivity activity = new EntertainmentActivity
                    {
                        DateStartTime = dateTime,
                        Title = title,
                        Cost = cost,
                        MinParticipants = minParticipants
                    };

                    manager.AddEntertainmentActivity(activity);
                }

                MessageBox.Show("Activity added successfully!");

                txtTitle.Clear();
                txtCost.Clear();
                txtLocation.Clear();
                txtMinParticipants.Clear();

                LoadActivitiesToGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to add activity:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SearchDate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbActivityType.SelectedItem == null)
                {
                    MessageBox.Show("Please select an activity type.");
                    return;
                }

                if (cmbSearchCondition.SelectedItem == null)
                {
                    MessageBox.Show("Please select a search condition.");
                    return;
                }

                string selectedType = cmbActivityType.SelectedItem.ToString();
                string searchCondition = cmbSearchCondition.SelectedItem.ToString();

                DateTime searchDate = dtpSearchDate.Value.Date;

                ActivityDatabaseManager manager = new ActivityDatabaseManager();

                List<ActivityDisplayModel> activities = manager.SearchActivitiesByDate(searchDate, searchCondition);

                // Filter by activity type if Fitness or Entertainment is selected.
                if (selectedType == "Fitness" || selectedType == "Entertainment")
                {
                    activities = activities.Where(a => a.ActivityType == selectedType).ToList();
                }

                activities = activities.OrderBy(a => a.DateStartTime).ToList();
                dgvActivities.DataSource = activities;

                if (activities.Count == 0)
                {
                    MessageBox.Show("No activities found matching your search.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to search activities:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadActivitiesToGrid()
        {
            try
            {
                ActivityDatabaseManager manager = new ActivityDatabaseManager();
                List<ActivityDisplayModel> activities = manager.GetAllActivities();

                string selectedType = cmbActivityType.SelectedItem?.ToString() ?? "All";
                if (selectedType == "Fitness" || selectedType == "Entertainment")
                {
                    activities = activities.Where(a => a.ActivityType == selectedType).ToList();
                }

                dgvActivities.DataSource = activities;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load activities from the database:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvActivities_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvActivities.Columns.Contains("DateStartTime"))
            {
                dgvActivities.Columns["DateStartTime"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dgvActivities.Columns.Contains("Cost"))
            {
                dgvActivities.Columns["Cost"].DefaultCellStyle.Format = "C2";
            }
        }

        private void btnExportActivities_Click(object sender, EventArgs e)
        {
            if (cmbActivityType.SelectedItem.ToString() == "All")
            {
                MessageBox.Show("Please select Entertainment or Fitness before exporting.");
                return;
            }

            if (cmbActivityType.SelectedItem == null)
            {
                MessageBox.Show("Please select an activity type.");
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV Files (*.csv)|*.csv";
                saveDialog.Title = "Export Activities";
                saveDialog.FileName = "ExportedActivities.csv";

                if (saveDialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    if (cmbActivityType.SelectedItem.ToString() == "Fitness")
                    {
                        List<FitnessActivity> activities = fitnessManager.ReadActivities();
                        FitnessCsvManager exportManager = new FitnessCsvManager(saveDialog.FileName);
                        exportManager.WriteActivities(activities);
                    }
                    else
                    {
                        List<EntertainmentActivity> activities = entertainmentManager.ReadActivities();
                        EntertainmentCsvManager exportManager = new EntertainmentCsvManager(saveDialog.FileName);
                        exportManager.WriteActivities(activities);
                    }
                    MessageBox.Show("Activities exported successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblDateTime_Click(object sender, EventArgs e)
        {

        }

        private void dtpSearchDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtLocation_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
