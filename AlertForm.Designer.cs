namespace SmartTourBus
{
    partial class AlertForm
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
            lblTitle = new Label();
            panel1 = new Panel();
            btnOk = new Button();
            lblLine1 = new Label();
            lblLine2 = new Label();
            lblLine3 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ActiveCaptionText;
            lblTitle.Location = new Point(768, 36);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(405, 66);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SENSOR REPORT";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1911, 104);
            panel1.TabIndex = 1;
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOk.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOk.Location = new Point(1736, 1112);
            btnOk.Margin = new Padding(5);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(156, 72);
            btnOk.TabIndex = 7;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click_1;
            // 
            // lblLine1
            // 
            lblLine1.Anchor = AnchorStyles.None;
            lblLine1.AutoSize = true;
            lblLine1.BackColor = Color.Transparent;
            lblLine1.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblLine1.Location = new Point(421, 475);
            lblLine1.Margin = new Padding(5, 0, 5, 0);
            lblLine1.Name = "lblLine1";
            lblLine1.Size = new Size(100, 40);
            lblLine1.TabIndex = 8;
            lblLine1.Text = "label1";
            // 
            // lblLine2
            // 
            lblLine2.Anchor = AnchorStyles.None;
            lblLine2.AutoSize = true;
            lblLine2.BackColor = Color.Transparent;
            lblLine2.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblLine2.Location = new Point(421, 609);
            lblLine2.Margin = new Padding(5, 0, 5, 0);
            lblLine2.Name = "lblLine2";
            lblLine2.Size = new Size(100, 40);
            lblLine2.TabIndex = 9;
            lblLine2.Text = "label2";
            // 
            // lblLine3
            // 
            lblLine3.Anchor = AnchorStyles.None;
            lblLine3.AutoSize = true;
            lblLine3.BackColor = Color.Transparent;
            lblLine3.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblLine3.Location = new Point(421, 751);
            lblLine3.Margin = new Padding(5, 0, 5, 0);
            lblLine3.Name = "lblLine3";
            lblLine3.Size = new Size(100, 40);
            lblLine3.TabIndex = 10;
            lblLine3.Text = "label3";
            // 
            // AlertForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.sensor_report_glass;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1911, 1203);
            Controls.Add(lblLine3);
            Controls.Add(lblLine2);
            Controls.Add(lblLine1);
            Controls.Add(btnOk);
            Controls.Add(panel1);
            Margin = new Padding(5);
            Name = "AlertForm";
            Text = "AlertForm";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Panel panel1;
        private Button btnOk;
        private Label lblLine1;
        private Label lblLine2;
        private Label lblLine3;
    }
}