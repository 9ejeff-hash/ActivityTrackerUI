using SixLabors.Fonts;
using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Linq;


namespace ActivityTrackerUI
{
    public partial class Form1 : Form
    {
        ActivityManager manager = new ActivityManager();

        // track current scanned operator 
        private string currentbadgeId = "";

        // Activity list 
        private List<string> activityList = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            activityList.AddRange(new string[]
            {
                "Receiving 1 (Trailers from NAMI 2) Unloading Replenishing Process",
                "Small Packages Processing",
                "Unload Incoming Pallet Trailer",
                "Dumping Empty Hoppers",
                "Put Away Material in Racks (Mixing, CC, PT)",
                "Check and Audit Black Plastic Pallet for Cimbar Shipment",
                "Processing of BC-213 and BC-740",
                "Inventory Audit Process",
                "Inventory Count and Scanning",
                "5-S Cleaning",
                "Safety Training",
                "Break"
            });


            // Hide grids 
            gridActive.Visible = false;
            gridSummary.Visible = false;
            gridLog.Visible = false;

            RefreshAll();
        }
        private void txtBadge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string badgeId = txtBadge.Text;
                if (string.IsNullOrWhiteSpace(badgeId))
                    return;
                HandleBadgeScan(badgeId);
                txtBadge.Clear();
            }
        }
        // Core logic 
        private void HandleBadgeScan(string badgeId)
        {
            currentbadgeId = badgeId;
            lblCurrentOperator.Text = $"Operator: {currentbadgeId}";

            var record = manager.EndActivity(badgeId);

            if (record != null)
            {
                MessageBox.Show($"Ended {record.Activity}\nDuration {record.Duration}");
            }
            //IF no session 

            var activities = activityList;

            ActivitySelectionForm form = new ActivitySelectionForm(activities);

            if (form.ShowDialog() == DialogResult.OK)
            {
                string selectedActivity = form.SelectedActivity;

                manager.StartActivity(badgeId, selectedActivity);

                MessageBox.Show($"Started {selectedActivity}");
            }
            RefreshAll();
        }
        private void btnEndShift_Click(object sender, EventArgs e)
        {
            manager.EndAllSessions();
            RefreshAll();
            MessageBox.Show("All sessions ended");
        }

        private void btnSupervisorView_Click(object sender, EventArgs e)
        {
            SupervisorForm form = new SupervisorForm(manager);
            form.ShowDialog();
        }
        private void RefreshAll()
        {
            RefreshGrid();
            RefreshActiveGrid();
            RefreshSummary();
        }

        // Show ONLY current operator logs
        private void RefreshGrid()
        {
            gridLog.DataSource = null;

            if (string.IsNullOrWhiteSpace(currentbadgeId))
            {
                gridLog.DataSource = manager.activityLog;
            }
            else
            {
                gridLog.DataSource = manager.activityLog
                    .Where(x => x.badgeId == currentbadgeId)
                    .ToList();
            }
        }

        private void RefreshActiveGrid()
        {
            gridActive.DataSource = null;
            gridActive.DataSource = manager.activeSessions.Values.ToList();
        }
        private void RefreshSummary()
        {
            var summary = manager.activityLog
                .GroupBy(x => x.badgeId)
                .Select(g => new
                {
                    Badge = g.Key,
                    TotalMinutes = g.Sum(x => x.Duration.TotalMinutes),
                    Activities = g.Count()
                })
                .ToList();
            gridSummary.DataSource = null;
            gridSummary.DataSource = summary;
        }

        private void btnSummaryGrid_Click_1(object sender, EventArgs e)
        {
            SummaryGridForm form = new SummaryGridForm(manager);
            form.ShowDialog();
        }
    }

}
