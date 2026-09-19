namespace SmartTourBus
{
    partial class MainMenuForm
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
            btnPassenger = new Button();
            btnDriver = new Button();
            btnEmployee = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // btnPassenger
            // 
            btnPassenger.Anchor = AnchorStyles.None;
            btnPassenger.Font = new Font("Microsoft Sans Serif", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPassenger.Location = new Point(510, 329);
            btnPassenger.Margin = new Padding(5);
            btnPassenger.Name = "btnPassenger";
            btnPassenger.Size = new Size(196, 87);
            btnPassenger.TabIndex = 1;
            btnPassenger.Text = "Passenger";
            btnPassenger.UseVisualStyleBackColor = true;
            btnPassenger.Click += btnPassenger_Click;
            // 
            // btnDriver
            // 
            btnDriver.Anchor = AnchorStyles.None;
            btnDriver.Font = new Font("Microsoft Sans Serif", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDriver.Location = new Point(510, 488);
            btnDriver.Margin = new Padding(5);
            btnDriver.Name = "btnDriver";
            btnDriver.Size = new Size(196, 89);
            btnDriver.TabIndex = 2;
            btnDriver.Text = "Driver";
            btnDriver.UseVisualStyleBackColor = true;
            btnDriver.Click += btnDriver_Click;
            // 
            // btnEmployee
            // 
            btnEmployee.Anchor = AnchorStyles.None;
            btnEmployee.Font = new Font("Microsoft Sans Serif", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEmployee.Location = new Point(510, 653);
            btnEmployee.Margin = new Padding(5);
            btnEmployee.Name = "btnEmployee";
            btnEmployee.Size = new Size(196, 90);
            btnEmployee.TabIndex = 3;
            btnEmployee.Text = "Employee";
            btnEmployee.UseVisualStyleBackColor = true;
            btnEmployee.Click += btnEmployee_Click;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(1014, 1057);
            btnBack.Margin = new Padding(5);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(218, 72);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1246, 1143);
            Controls.Add(btnBack);
            Controls.Add(btnEmployee);
            Controls.Add(btnDriver);
            Controls.Add(btnPassenger);
            Margin = new Padding(5);
            Name = "MainMenuForm";
            Text = "Menu";
            FormClosing += MainMenuForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Button btnPassenger;
        private Button btnDriver;
        private Button btnEmployee;
        private Button btnBack;
    }
}