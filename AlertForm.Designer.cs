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
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(279, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(249, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SENSOR REPORT";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(781, 54);
            panel1.TabIndex = 1;
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOk.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOk.Location = new Point(673, 321);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(96, 45);
            btnOk.TabIndex = 7;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click_1;
            // 
            // lblLine1
            // 
            lblLine1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblLine1.AutoSize = true;
            lblLine1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLine1.Location = new Point(12, 101);
            lblLine1.Name = "lblLine1";
            lblLine1.Size = new Size(76, 31);
            lblLine1.TabIndex = 8;
            lblLine1.Text = "label1";
            // 
            // lblLine2
            // 
            lblLine2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblLine2.AutoSize = true;
            lblLine2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLine2.Location = new Point(12, 185);
            lblLine2.Name = "lblLine2";
            lblLine2.Size = new Size(76, 31);
            lblLine2.TabIndex = 9;
            lblLine2.Text = "label2";
            // 
            // lblLine3
            // 
            lblLine3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblLine3.AutoSize = true;
            lblLine3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLine3.Location = new Point(12, 274);
            lblLine3.Name = "lblLine3";
            lblLine3.Size = new Size(76, 31);
            lblLine3.TabIndex = 10;
            lblLine3.Text = "label3";
            // 
            // AlertForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(781, 378);
            Controls.Add(lblLine3);
            Controls.Add(lblLine2);
            Controls.Add(lblLine1);
            Controls.Add(btnOk);
            Controls.Add(panel1);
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