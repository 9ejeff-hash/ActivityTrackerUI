using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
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
                Button btn = new Button();
                btn.Text = activity;
                btn.Width = 500;
                btn.Height = 60;
                btn.Top = top;
                btn.Left = 20;

                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);

                btn.Click += (s, e) =>
                {
                    SelectedActivity = activity;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                };

                this.Controls.Add(btn);

                top += 70;
            }
            this.AutoScroll = true;
        }
    }
}
