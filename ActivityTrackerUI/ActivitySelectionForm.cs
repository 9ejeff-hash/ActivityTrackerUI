using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ActivityTrackerUI
{
    public partial class ActivitySelectionForm : Form
    {
        public string SelectedActivity { get; private set; }

        public ActivitySelectionForm(List<string> activities)
        {
            InitializeComponent();
            CreateButtons(activities);
        }

        private void CreateButtons(List<string> activities)
        {
            int top = 20;

            foreach (var activity in activities)
            {
                Button btn = new Button
                {
                    Text = activity,
                    Width = 500,
                    Height = 60,
                    Top = top,
                    Left = 20,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold)
                };

                // 🛑 Make End Shift visually different
                if (activity.Contains("END SHIFT"))
                {
                    btn.BackColor = Color.DarkRed;
                    btn.ForeColor = Color.White;
                }

                btn.Click += (s, e) =>
                {
                    SelectedActivity = activity;
                    DialogResult = DialogResult.OK;
                    Close();
                };

                Controls.Add(btn);
                top += 70;
            }

            AutoScroll = true;
        }
    }
}