namespace ActivityTrackerUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtBadge = new TextBox();
            btnEndShift = new Button();
            label1 = new Label();
            lblCurrentOperator = new Label();
            btnSupervisorView = new Button();
            gridSummary = new DataGridView();
            gridActive = new DataGridView();
            gridLog = new DataGridView();
            btnSummaryGrid = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)gridSummary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridActive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridLog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtBadge
            // 
            txtBadge.Location = new Point(59, 107);
            txtBadge.Name = "txtBadge";
            txtBadge.Size = new Size(121, 23);
            txtBadge.TabIndex = 1;
            txtBadge.TextChanged += txtBadge_TextChanged;
            // 
            // btnEndShift
            // 
            btnEndShift.Location = new Point(12, 355);
            btnEndShift.Name = "btnEndShift";
            btnEndShift.Size = new Size(284, 88);
            btnEndShift.TabIndex = 4;
            btnEndShift.Text = "End Shift ";
            btnEndShift.UseVisualStyleBackColor = true;
            btnEndShift.Click += btnEndShift_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 43);
            label1.Name = "label1";
            label1.Size = new Size(259, 41);
            label1.TabIndex = 8;
            label1.Text = "Scan Badge ID ";
            // 
            // lblCurrentOperator
            // 
            lblCurrentOperator.AutoSize = true;
            lblCurrentOperator.Location = new Point(226, 107);
            lblCurrentOperator.Name = "lblCurrentOperator";
            lblCurrentOperator.Size = new Size(97, 15);
            lblCurrentOperator.TabIndex = 9;
            lblCurrentOperator.Text = "Current Operator";
            // 
            // btnSupervisorView
            // 
            btnSupervisorView.Location = new Point(12, 257);
            btnSupervisorView.Name = "btnSupervisorView";
            btnSupervisorView.Size = new Size(284, 83);
            btnSupervisorView.TabIndex = 10;
            btnSupervisorView.Text = "Supervisor View ";
            btnSupervisorView.UseVisualStyleBackColor = true;
            btnSupervisorView.Click += btnSupervisorView_Click;
            // 
            // gridSummary
            // 
            gridSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSummary.Location = new Point(499, 21);
            gridSummary.Name = "gridSummary";
            gridSummary.Size = new Size(240, 150);
            gridSummary.TabIndex = 11;
            // 
            // gridActive
            // 
            gridActive.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridActive.Location = new Point(499, 190);
            gridActive.Name = "gridActive";
            gridActive.Size = new Size(240, 150);
            gridActive.TabIndex = 12;
            // 
            // gridLog
            // 
            gridLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridLog.Location = new Point(646, 423);
            gridLog.Name = "gridLog";
            gridLog.Size = new Size(40, 15);
            gridLog.TabIndex = 13;
            // 
            // btnSummaryGrid
            // 
            btnSummaryGrid.Location = new Point(315, 355);
            btnSummaryGrid.Name = "btnSummaryGrid";
            btnSummaryGrid.Size = new Size(273, 88);
            btnSummaryGrid.TabIndex = 14;
            btnSummaryGrid.Text = "Summary";
            btnSummaryGrid.UseVisualStyleBackColor = true;
            btnSummaryGrid.Click += btnSummaryGrid_Click_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(333, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btnSummaryGrid);
            Controls.Add(gridLog);
            Controls.Add(gridActive);
            Controls.Add(gridSummary);
            Controls.Add(btnSupervisorView);
            Controls.Add(lblCurrentOperator);
            Controls.Add(label1);
            Controls.Add(btnEndShift);
            Controls.Add(txtBadge);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridSummary).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridActive).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridLog).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtBadge;
        private Button btnEndShift;
        private Label label1;
        private Label lblCurrentOperator;
        private Button btnSupervisorView;
        private DataGridView gridSummary;
        private DataGridView gridActive;
        private DataGridView gridLog;
        private Button btnSummaryGrid;
        private PictureBox pictureBox1;
    }
}
