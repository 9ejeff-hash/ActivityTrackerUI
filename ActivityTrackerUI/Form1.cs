using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ActivityTrackerUI
{
    public partial class Form1 : Form
    {
        ActivityManager manager = new ActivityManager();

        private string currentbadgeId = "";
        private List<string> activityList = new List<string>();

        private System.Windows.Forms.Timer scanTimer;
        private string pendingScan = "";

        public Form1()
        {
            InitializeComponent();

            scanTimer = new System.Windows.Forms.Timer();
            scanTimer.Interval = 200;
            scanTimer.Tick += ScanTimer_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 🛑 END SHIFT always at top
            activityList.Add("🛑 END SHIFT");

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

            gridActive.Visible = false;
            gridSummary.Visible = false;
            gridLog.Visible = false;

            RefreshAll();
        }

        // =========================
        // SCANNER INPUT
        // =========================
        private void txtBadge_TextChanged(object sender, EventArgs e)
        {
            pendingScan = txtBadge.Text;

            scanTimer.Stop();
            scanTimer.Start();
        }

        private void ScanTimer_Tick(object sender, EventArgs e)
        {
            scanTimer.Stop();

            if (string.IsNullOrWhiteSpace(pendingScan))
                return;

            string badgeId = manager.NormalizeBadge(pendingScan);

            txtBadge.Clear();
            pendingScan = "";

            string name = manager.GetOperatorName(badgeId);

            if (name == badgeId)
            {
                MessageBox.Show("Invalid Badge ID", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            HandleBadgeScan(badgeId);
        }

        // =========================
        // CORE LOGIC
        // =========================
        private void HandleBadgeScan(string badgeId)
        {
            currentbadgeId = badgeId;

            string name = manager.GetOperatorName(badgeId);
            lblCurrentOperator.Text = $"Operator: {name}";

            // auto end previous activity on scan
            var record = manager.EndActivity(badgeId);

            if (record != null)
            {
                MessageBox.Show(
                    $"Ended: {record.Activity}\nDuration: {record.Duration.TotalMinutes:F1} min"
                );
            }

            ActivitySelectionForm form = new ActivitySelectionForm(activityList);

            if (form.ShowDialog() == DialogResult.OK)
            {
                string selected = form.SelectedActivity;

                // 🛑 END SHIFT CONFIRMATION
                if (selected.Contains("END SHIFT"))
                {
                    var confirm = MessageBox.Show(
                        "Are you sure you want to end your shift?",
                        "Confirm End Shift",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (confirm == DialogResult.Yes)
                    {
                        var shiftRecord = manager.EndActivity(badgeId);

                        if (shiftRecord != null)
                        {
                            MessageBox.Show(
                                $"Shift Ended\nLast Activity: {shiftRecord.Activity}\nTime: {shiftRecord.Duration.TotalMinutes:F1} min"
                            );
                        }
                    }
                    else
                    {
                        // cancelled → do nothing
                        return;
                    }
                }
                else
                {
                    // normal activity start
                    manager.StartActivity(badgeId, selected);
                    MessageBox.Show($"Started: {selected}");
                }
            }

            RefreshAll();
        }

        // =========================
        // BUTTONS
        // =========================
        private void btnEndShift_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "End ALL active sessions?",
                "Confirm Shift End",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                manager.EndAllSessions();
                RefreshAll();
                MessageBox.Show("All sessions ended");
            }
        }

        private void btnSupervisorView_Click(object sender, EventArgs e)
        {
            SupervisorForm form = new SupervisorForm(manager);
            form.ShowDialog();
        }

        private void btnSummaryGrid_Click_1(object sender, EventArgs e)
        {
            SummaryGridForm form = new SummaryGridForm(manager);
            form.ShowDialog();
        }

        // =========================
        // REFRESH UI
        // =========================
        private void RefreshAll()
        {
            RefreshGrid();
            RefreshActiveGrid();
            RefreshSummary();
        }

        private void RefreshGrid()
        {
            gridLog.DataSource = null;

            gridLog.DataSource = string.IsNullOrWhiteSpace(currentbadgeId)
                ? manager.activityLog
                : manager.activityLog.Where(x => x.badgeId == currentbadgeId).ToList();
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
    }
}
