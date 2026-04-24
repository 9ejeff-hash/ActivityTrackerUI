using System;
using System.Linq;
using System.Windows.Forms;

namespace ActivityTrackerUI
{
    public partial class SummaryGridForm : Form
    {
        private ActivityManager manager;
        private DataGridView grid;
        private ComboBox cmbOperator;

        public SummaryGridForm(ActivityManager mgr)
        {
            manager = mgr;
            BuildUI();          // 👈 NOT InitializeComponent
            LoadOperators();
            RefreshGrid();
        }

        private void BuildUI()
        {
            this.Text = "Activity Summary Grid";
            this.Size = new System.Drawing.Size(800, 600);

            cmbOperator = new ComboBox
            {
                Left = 20,
                Top = 20,
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbOperator.SelectedIndexChanged += (s, e) => RefreshGrid();

            grid = new DataGridView
            {
                Left = 20,
                Top = 60,
                Width = 740,
                Height = 480,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.Add(cmbOperator);
            this.Controls.Add(grid);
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
        private void RefreshGrid()
        {
            var selected = cmbOperator.SelectedItem?.ToString();

            var data = manager.activityLog
                .GroupBy(x => new { x.badgeId, x.Activity })
                .Select(g => new
                {
                    BadgeId = g.Key.badgeId, // keep raw for filtering
                    Operator = manager.GetOperatorName(g.Key.badgeId),
                    Activity = g.Key.Activity,
                    TotalMinutes = Math.Round(
                        g.Sum(x => (x.EndTime - x.StartTime).TotalMinutes), 1)
                })
                .Where(x => selected == "ALL"
                            || selected == null
                            || x.Operator == selected)
                .OrderBy(x => x.Operator)
                .ThenBy(x => x.Activity)
                .ToList();

            grid.DataSource = null;
            grid.DataSource = data;
        }
       
      
    }
}
