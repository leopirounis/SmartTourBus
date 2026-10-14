namespace SmartTourBus
{
    partial class EmployeeForm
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
            btnBack = new Button();
            btnOpenRoofManagement = new Button();
            btnRecieveOrder = new Button();
            btnReceiveOrder = new Button();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(365, 646);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 45);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnOpenRoofManagement
            // 
            btnOpenRoofManagement.Anchor = AnchorStyles.None;
            btnOpenRoofManagement.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOpenRoofManagement.Location = new Point(154, 384);
            btnOpenRoofManagement.Name = "btnOpenRoofManagement";
            btnOpenRoofManagement.Size = new Size(230, 38);
            btnOpenRoofManagement.TabIndex = 8;
            btnOpenRoofManagement.Text = "Roof Management";
            btnOpenRoofManagement.UseVisualStyleBackColor = true;
            btnOpenRoofManagement.Click += btnOpenRoofManagement_Click;
            // 
            // btnRecieveOrder
            // 
            btnRecieveOrder.Location = new Point(0, 0);
            btnRecieveOrder.Name = "btnRecieveOrder";
            btnRecieveOrder.Size = new Size(75, 23);
            btnRecieveOrder.TabIndex = 0;
            // 
            // btnReceiveOrder
            // 
            btnReceiveOrder.Anchor = AnchorStyles.None;
            btnReceiveOrder.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReceiveOrder.Location = new Point(154, 311);
            btnReceiveOrder.Name = "btnReceiveOrder";
            btnReceiveOrder.Size = new Size(230, 39);
            btnReceiveOrder.TabIndex = 9;
            btnReceiveOrder.Text = "Order Management";
            btnReceiveOrder.UseVisualStyleBackColor = true;
            btnReceiveOrder.Click += btnReceiveOrder_Click;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.employee;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(511, 703);
            Controls.Add(btnReceiveOrder);
            Controls.Add(btnOpenRoofManagement);
            Controls.Add(btnBack);
            DoubleBuffered = true;
            Name = "EmployeeForm";
            Text = "Employee ";
            FormClosing += EmployeeForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Button btnBack;
        private Button btnOpenRoofManagement;
        private Button btnRecieveOrder;
        private Button btnReceiveOrder;
    }
}