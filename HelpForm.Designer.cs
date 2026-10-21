namespace SmartTourBus
{
    partial class HelpForm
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
            btnCloseHelp = new Button();
            lblHelpContent = new Label();
            btnGeneralHelp = new Button();
            btnDriverHelp = new Button();
            btnEmployeeHelp = new Button();
            btnPassengerHelp = new Button();
            SuspendLayout();
            // 
            // btnCloseHelp
            // 
            btnCloseHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCloseHelp.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCloseHelp.Location = new Point(659, 267);
            btnCloseHelp.Name = "btnCloseHelp";
            btnCloseHelp.Size = new Size(134, 45);
            btnCloseHelp.TabIndex = 7;
            btnCloseHelp.Text = "Back";
            btnCloseHelp.UseVisualStyleBackColor = true;
            btnCloseHelp.Click += btnCloseHelp_Click;
            // 
            // lblHelpContent
            // 
            lblHelpContent.Anchor = AnchorStyles.None;
            lblHelpContent.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHelpContent.Location = new Point(12, 73);
            lblHelpContent.Name = "lblHelpContent";
            lblHelpContent.Size = new Size(781, 181);
            lblHelpContent.TabIndex = 8;
            lblHelpContent.Text = "lblHelpContent";
            // 
            // btnGeneralHelp
            // 
            btnGeneralHelp.Anchor = AnchorStyles.None;
            btnGeneralHelp.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGeneralHelp.Location = new Point(15, 12);
            btnGeneralHelp.Name = "btnGeneralHelp";
            btnGeneralHelp.Size = new Size(181, 44);
            btnGeneralHelp.TabIndex = 9;
            btnGeneralHelp.Text = "General Help";
            btnGeneralHelp.UseVisualStyleBackColor = true;
            btnGeneralHelp.Click += btnGeneralHelp_Click;
            // 
            // btnDriverHelp
            // 
            btnDriverHelp.Anchor = AnchorStyles.None;
            btnDriverHelp.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDriverHelp.Location = new Point(202, 12);
            btnDriverHelp.Name = "btnDriverHelp";
            btnDriverHelp.Size = new Size(188, 44);
            btnDriverHelp.TabIndex = 10;
            btnDriverHelp.Text = "Driver's Help";
            btnDriverHelp.UseVisualStyleBackColor = true;
            btnDriverHelp.Click += btnDriverHelp_Click;
            // 
            // btnEmployeeHelp
            // 
            btnEmployeeHelp.Anchor = AnchorStyles.None;
            btnEmployeeHelp.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEmployeeHelp.Location = new Point(597, 12);
            btnEmployeeHelp.Name = "btnEmployeeHelp";
            btnEmployeeHelp.Size = new Size(192, 44);
            btnEmployeeHelp.TabIndex = 11;
            btnEmployeeHelp.Text = "Employee's Help";
            btnEmployeeHelp.UseVisualStyleBackColor = true;
            btnEmployeeHelp.Click += btnEmployeeHelp_Click;
            // 
            // btnPassengerHelp
            // 
            btnPassengerHelp.Anchor = AnchorStyles.None;
            btnPassengerHelp.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPassengerHelp.Location = new Point(396, 12);
            btnPassengerHelp.Name = "btnPassengerHelp";
            btnPassengerHelp.Size = new Size(195, 44);
            btnPassengerHelp.TabIndex = 12;
            btnPassengerHelp.Text = "Passenger's Help";
            btnPassengerHelp.UseVisualStyleBackColor = true;
            btnPassengerHelp.Click += btnPassengerHelp_Click;
            // 
            // HelpForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(805, 324);
            Controls.Add(btnPassengerHelp);
            Controls.Add(btnEmployeeHelp);
            Controls.Add(btnDriverHelp);
            Controls.Add(btnGeneralHelp);
            Controls.Add(lblHelpContent);
            Controls.Add(btnCloseHelp);
            Name = "HelpForm";
            Text = "Help";
            FormClosing += HelpForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Button btnCloseHelp;
        private Label lblHelpContent;
        private Button btnGeneralHelp;
        private Button btnDriverHelp;
        private Button btnEmployeeHelp;
        private Button btnPassengerHelp;
    }
}