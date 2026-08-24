namespace SmartTourBus
{
    partial class AIVacuumForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            progressBarVacuum = new ProgressBar();
            lblStatus = new Label();
            btnBack = new Button();
            lblResult = new Label();
            title = new Label();
            titlePanel = new Panel();
            titlePanel.SuspendLayout();
            SuspendLayout();
            // 
            // progressBarVacuum
            // 
            progressBarVacuum.Location = new Point(130, 193);
            progressBarVacuum.Name = "progressBarVacuum";
            progressBarVacuum.Size = new Size(523, 62);
            progressBarVacuum.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(130, 149);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(102, 31);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "lblStatus";
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(665, 388);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 45);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click_1;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(130, 275);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(102, 31);
            lblResult.TabIndex = 7;
            lblResult.Text = "lblResult";
            // 
            // title
            // 
            title.Anchor = AnchorStyles.Top;
            title.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title.Location = new Point(297, 19);
            title.Name = "title";
            title.Size = new Size(191, 54);
            title.TabIndex = 8;
            title.Text = "AI Vacuum";
            // 
            // titlePanel
            // 
            titlePanel.BorderStyle = BorderStyle.FixedSingle;
            titlePanel.Controls.Add(title);
            titlePanel.Dock = DockStyle.Top;
            titlePanel.Location = new Point(0, 0);
            titlePanel.Name = "titlePanel";
            titlePanel.Size = new Size(811, 85);
            titlePanel.TabIndex = 9;
            // 
            // AIVacuumForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(811, 445);
            Controls.Add(titlePanel);
            Controls.Add(lblResult);
            Controls.Add(btnBack);
            Controls.Add(lblStatus);
            Controls.Add(progressBarVacuum);
            Name = "AIVacuumForm";
            Text = "AIVacuumForm";
            titlePanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBarVacuum;
        private Label lblStatus;
        private Button btnBack;
        private Label lblResult;
        private Label title;
        private Panel titlePanel;
    }
}