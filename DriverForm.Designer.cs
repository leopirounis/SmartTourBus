namespace SmartTourBus
{
    partial class DriverForm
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
            panel1 = new Panel();
            label1 = new Label();
            btnDrivingDash = new Button();
            btnClimateControl = new Button();
            btnAIVacuum = new Button();
            btnDriverOrder = new Button();
            btnBack = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1565, 116);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(573, 19);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(427, 81);
            label1.TabIndex = 0;
            label1.Text = "Driver's Menu";
            // 
            // btnDrivingDash
            // 
            btnDrivingDash.Anchor = AnchorStyles.None;
            btnDrivingDash.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDrivingDash.Location = new Point(652, 275);
            btnDrivingDash.Margin = new Padding(5);
            btnDrivingDash.Name = "btnDrivingDash";
            btnDrivingDash.Size = new Size(296, 72);
            btnDrivingDash.TabIndex = 1;
            btnDrivingDash.Text = "Sensor Report";
            btnDrivingDash.UseVisualStyleBackColor = true;
            btnDrivingDash.Click += btnDrivingDash_Click;
            // 
            // btnClimateControl
            // 
            btnClimateControl.Anchor = AnchorStyles.None;
            btnClimateControl.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClimateControl.Location = new Point(652, 419);
            btnClimateControl.Margin = new Padding(5);
            btnClimateControl.Name = "btnClimateControl";
            btnClimateControl.Size = new Size(296, 78);
            btnClimateControl.TabIndex = 2;
            btnClimateControl.Text = "Climate Control ";
            btnClimateControl.UseVisualStyleBackColor = true;
            btnClimateControl.Click += btnClimateControl_Click;
            // 
            // btnAIVacuum
            // 
            btnAIVacuum.Anchor = AnchorStyles.None;
            btnAIVacuum.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAIVacuum.Location = new Point(652, 571);
            btnAIVacuum.Margin = new Padding(5);
            btnAIVacuum.Name = "btnAIVacuum";
            btnAIVacuum.Size = new Size(296, 78);
            btnAIVacuum.TabIndex = 3;
            btnAIVacuum.Text = "AI Vacuum";
            btnAIVacuum.UseVisualStyleBackColor = true;
            btnAIVacuum.Click += btnAIVacuum_Click;
            // 
            // btnDriverOrder
            // 
            btnDriverOrder.Anchor = AnchorStyles.None;
            btnDriverOrder.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDriverOrder.Location = new Point(652, 720);
            btnDriverOrder.Margin = new Padding(5);
            btnDriverOrder.Name = "btnDriverOrder";
            btnDriverOrder.Size = new Size(296, 78);
            btnDriverOrder.TabIndex = 4;
            btnDriverOrder.Text = "Order";
            btnDriverOrder.UseVisualStyleBackColor = true;
            btnDriverOrder.Click += btnDriverOrder_Click;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(1328, 875);
            btnBack.Margin = new Padding(5);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(218, 72);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // DriverForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1565, 966);
            Controls.Add(btnBack);
            Controls.Add(btnDriverOrder);
            Controls.Add(btnAIVacuum);
            Controls.Add(btnClimateControl);
            Controls.Add(btnDrivingDash);
            Controls.Add(panel1);
            Margin = new Padding(5);
            Name = "DriverForm";
            Text = "Driver";
            FormClosing += DriverForm_FormClosing;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btnDrivingDash;
        private Button btnClimateControl;
        private Button btnAIVacuum;
        private Button btnDriverOrder;
        private Button btnBack;
    }
}