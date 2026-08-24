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
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(963, 73);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(363, 8);
            label1.Name = "label1";
            label1.Size = new Size(264, 50);
            label1.TabIndex = 0;
            label1.Text = "Driver's Menu";
            // 
            // btnDrivingDash
            // 
            btnDrivingDash.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDrivingDash.Location = new Point(401, 172);
            btnDrivingDash.Name = "btnDrivingDash";
            btnDrivingDash.Size = new Size(182, 45);
            btnDrivingDash.TabIndex = 1;
            btnDrivingDash.Text = "Sensor Report";
            btnDrivingDash.UseVisualStyleBackColor = true;
            btnDrivingDash.Click += btnDrivingDash_Click;
            // 
            // btnClimateControl
            // 
            btnClimateControl.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClimateControl.Location = new Point(401, 262);
            btnClimateControl.Name = "btnClimateControl";
            btnClimateControl.Size = new Size(182, 49);
            btnClimateControl.TabIndex = 2;
            btnClimateControl.Text = "Climate Control ";
            btnClimateControl.UseVisualStyleBackColor = true;
            btnClimateControl.Click += btnClimateControl_Click;
            // 
            // btnAIVacuum
            // 
            btnAIVacuum.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAIVacuum.Location = new Point(401, 357);
            btnAIVacuum.Name = "btnAIVacuum";
            btnAIVacuum.Size = new Size(182, 49);
            btnAIVacuum.TabIndex = 3;
            btnAIVacuum.Text = "AI Vacuum";
            btnAIVacuum.UseVisualStyleBackColor = true;
            btnAIVacuum.Click += btnAIVacuum_Click;
            // 
            // btnDriverOrder
            // 
            btnDriverOrder.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDriverOrder.Location = new Point(401, 450);
            btnDriverOrder.Name = "btnDriverOrder";
            btnDriverOrder.Size = new Size(182, 49);
            btnDriverOrder.TabIndex = 4;
            btnDriverOrder.Text = "Order";
            btnDriverOrder.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(817, 547);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 45);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // DriverForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(963, 604);
            Controls.Add(btnBack);
            Controls.Add(btnDriverOrder);
            Controls.Add(btnAIVacuum);
            Controls.Add(btnClimateControl);
            Controls.Add(btnDrivingDash);
            Controls.Add(panel1);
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