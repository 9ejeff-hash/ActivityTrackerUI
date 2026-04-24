using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace ActivityTrackerUI
{
    public partial class SupervisorForm : Form
    {
        private ActivityManager manager;

        private FlowLayoutPanel flowActive;
        private FlowLayoutPanel flowSummary;
        private ComboBox cmbOperator;

        private System.Windows.Forms.Timer refreshTimer;

        public SupervisorForm(ActivityManager mgr)
        {
            InitializeComponent();
            manager = mgr;

            this.Load += SupervisorForm_Load;
        }

        private void SupervisorForm_Load(object sender, EventArgs e)
        {
            LoadOperators();
            RefreshAll();

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, ev) => RefreshAll();
            refreshTimer.Start();
        }

        private void RefreshAll()
        {
            RefreshActiveCards();
            RefreshSummaryCards();
        }

        // 🟢 ACTIVE (WORKING)
        private void RefreshActiveCards()
        {
            flowActive.Controls.Clear();

            var selected = cmbOperator.SelectedItem?.ToString();

            var sessions = manager.activeSessions
                .Where(x => selected == "ALL" || selected == null || x.Key == selected);

            foreach (var s in sessions)
            {
                var duration = DateTime.Now - s.Value.StartTime;

                Panel card = CreateCard(300);

                int y = 10;

                card.Controls.Add(CreateTitle($"Operator {manager.GetOperatorName(s.Key)}", y));
                y += 30;

                card.Controls.Add(CreateWrappedText($"Activity:\n{s.Value.Activity}", y));
                y += 60;

                card.Controls.Add(CreateWrappedText(
                    $"Time: {Math.Round(duration.TotalMinutes, 1)} min",
                    y
                ));

                ApplyColor(card, duration.TotalMinutes);

                flowActive.Controls.Add(card);
            }
        }

        // 🔵 SUMMARY (FIXED TIME CALCULATION)
        private void RefreshSummaryCards()
        {
            flowSummary.Controls.Clear();

            var selected = cmbOperator.SelectedItem?.ToString();

            var grouped = manager.activityLog
                .Where(x => selected == "ALL" || selected == null || x.badgeId == selected)
                .GroupBy(x => x.badgeId);
          
            foreach (var op in grouped)
            {
                Panel card = CreateCard(320);

                int y = 10;

                card.Controls.Add(CreateTitle($"Operator {manager.GetOperatorName(op.Key)}", y));
                y += 30;

                var activities = op
    .GroupBy(x => x.Activity)
    .Select(g => new
    {
        Activity = g.Key,
        Min = g.Sum(x => (x.EndTime - x.StartTime).TotalMinutes)
    });

               
                foreach (var act in activities)
                {
                    card.Controls.Add(CreateWrappedText(act.Activity, y));
                    y += 35;

                    card.Controls.Add(CreateWrappedText(
                        $"Total Time: {act.Min}",
                        y
                    ));

                    y += 45;

                    Panel line = new Panel
                    {
                        Height = 1,
                        Width = 260,
                        BackColor = Color.LightGray,
                        Location = new Point(10, y)
                    };

                    card.Controls.Add(line);
                    y += 10;
                }

                foreach (var rec in op)
                {
                    Console.WriteLine($"{rec.badgeId} | {rec.Activity} | {rec.Duration.TotalMinutes}");
                }
                flowSummary.Controls.Add(card);
            }
        }

        // 🎨 CARD UI
        private Panel CreateCard(int width)
        {
            return new Panel
            {
                Width = width,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(15),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private Label CreateTitle(string text, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(10, y),
                AutoSize = true
            };
        }

        private Label CreateWrappedText(string text, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, y),
                Size = new Size(280, 60),
                AutoSize = false
            };
        }

        private void ApplyColor(Panel card, double minutes)
        {
            if (minutes > 60)
                card.BackColor = Color.FromArgb(255, 200, 200);
            else if (minutes > 30)
                card.BackColor = Color.FromArgb(255, 240, 200);
            else
                card.BackColor = Color.FromArgb(200, 255, 200);
        }

        private void LoadOperators()
        {
            var operators = manager.activityLog
                .Select(x => x.badgeId)
                .Distinct()
                .ToList();

            operators.Insert(0, "ALL");

            cmbOperator.DataSource = operators;
        }

        private void cmbOperator_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAll();
        }

        // 🧱 LAYOUT
        private void InitializeComponent()
        {
            this.Text = "Supervisor Dashboard";
            this.Size = new Size(1000, 700);
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9);

            Panel topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White
            };

            Label title = new Label
            {
                Text = "Operator Dashboard",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            cmbOperator = new ComboBox
            {
                Width = 150,
                Location = new Point(800, 15),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbOperator.SelectedIndexChanged += cmbOperator_SelectedIndexChanged;

            topPanel.Controls.Add(title);
            topPanel.Controls.Add(cmbOperator);

            Panel activePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 320
            };

            Label lblActive = new Label
            {
                Text = "Active Operators",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 5),
                AutoSize = true
            };

            flowActive = new FlowLayoutPanel
            {
                Location = new Point(0, 30),
                Size = new Size(1000, 280),
                AutoScroll = true,
                Padding = new Padding(20)
            };

            activePanel.Controls.Add(lblActive);
            activePanel.Controls.Add(flowActive);

            Panel summaryPanel = new Panel
            {
                Dock = DockStyle.Fill
            };

            Label lblSummary = new Label
            {
                Text = "Operator Summary",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 5),
                AutoSize = true
            };

            flowSummary = new FlowLayoutPanel
            {
                Location = new Point(0, 30),
                Size = new Size(1000, 500),
                AutoScroll = true,
                Padding = new Padding(20)
            };

            summaryPanel.Controls.Add(lblSummary);
            summaryPanel.Controls.Add(flowSummary);

            Controls.Add(summaryPanel);
            Controls.Add(activePanel);
            Controls.Add(topPanel);
        }
    }
}