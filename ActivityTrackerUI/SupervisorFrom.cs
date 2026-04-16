using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace ActivityTrackerUI
{
    public partial class SupervisorForm : Form
    {
        private ActivityManager manager;

        private DataGridView gridActive;
        private DataGridView gridSummary;
        private Button btnRefresh;
        private Label label1;
        private Label label2;
        private System.Windows.Forms.Timer refreshTimer;   // ✅ NEW

        public SupervisorForm(ActivityManager mgr)
        {
            InitializeComponent();   // MUST come first
            manager = mgr;

            this.Load += SupervisorForm_Load;
        }

        private void SupervisorForm_Load(object sender, EventArgs e)
        {
            RefreshAll();

            // ✅ Auto-refresh setup
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 500000; // 5 seconds
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshActive();
            RefreshSummary();
        }

        private void RefreshActive()
        {
            var activeList = manager.activeSessions
                .Select(x => new
                {
                    Bagde = x.Key,
                    Activity = x.Value.Activity,
                    StartTime = x.Value.StartTime,
                    DurationMinutes = (DateTime.Now - x.Value.StartTime).TotalMinutes
                })
                .ToList();
            gridActive.DataSource = null;
            gridActive.DataSource = activeList;
        }

        private void RefreshSummary()
        {
            var summary = manager.activityLog
                .GroupBy(x => new { x.badgeId, x.Activity })
                .Select(g => new
                {
                    Badge = g.Key.badgeId,
                    Activity = g.Key.Activity,
                    TotalMinutes = g.Sum(x => x.Duration.TotalMinutes),
                    
                })
                .OrderBy(x => x.Badge)
                .ThenBy(x => x.Activity)
                .ToList();

            gridSummary.DataSource = null;
            gridSummary.DataSource = summary;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void InitializeComponent()
        {
            gridActive = new DataGridView();
            gridSummary = new DataGridView();
            btnRefresh = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)gridActive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSummary).BeginInit();
            SuspendLayout();
            // 
            // gridActive
            // 
            gridActive.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridActive.Location = new Point(12, 94);
            gridActive.Name = "gridActive";
            gridActive.Size = new Size(295, 427);
            gridActive.TabIndex = 0;
            // 
            // gridSummary
            // 
            gridSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSummary.Location = new Point(324, 94);
            gridSummary.Name = "gridSummary";
            gridSummary.Size = new Size(298, 427);
            gridSummary.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(653, 249);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(235, 272);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(80, 69);
            label1.Name = "label1";
            label1.Size = new Size(155, 22);
            label1.TabIndex = 3;
            label1.Text = "Active Activities";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(434, 69);
            label2.Name = "label2";
            label2.Size = new Size(99, 22);
            label2.TabIndex = 4;
            label2.Text = "Summary";
            // 
            // SupervisorForm
            // 
            ClientSize = new Size(900, 533);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnRefresh);
            Controls.Add(gridSummary);
            Controls.Add(gridActive);
            Name = "SupervisorForm";
            Text = "Supervisor Dashboard";
            ((System.ComponentModel.ISupportInitialize)gridActive).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSummary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}