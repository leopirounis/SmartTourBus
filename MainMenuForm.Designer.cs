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
            SuspendLayout();
            // 
            // btnPassenger
            // 
            btnPassenger.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPassenger.Location = new Point(268, 165);
            btnPassenger.Name = "btnPassenger";
            btnPassenger.Size = new Size(111, 47);
            btnPassenger.TabIndex = 1;
            btnPassenger.Text = "Passenger";
            btnPassenger.UseVisualStyleBackColor = true;
            btnPassenger.Click += btnPassenger_Click;
            // 
            // btnDriver
            // 
            btnDriver.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDriver.Location = new Point(268, 257);
            btnDriver.Name = "btnDriver";
            btnDriver.Size = new Size(111, 47);
            btnDriver.TabIndex = 2;
            btnDriver.Text = "Driver";
            btnDriver.UseVisualStyleBackColor = true;
            btnDriver.Click += btnDriver_Click;
            // 
            // btnEmployee
            // 
            btnEmployee.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEmployee.Location = new Point(268, 350);
            btnEmployee.Name = "btnEmployee";
            btnEmployee.Size = new Size(111, 47);
            btnEmployee.TabIndex = 3;
            btnEmployee.Text = "Employee";
            btnEmployee.UseVisualStyleBackColor = true;
            btnEmployee.Click += btnEmployee_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(654, 605);
            Controls.Add(btnEmployee);
            Controls.Add(btnDriver);
            Controls.Add(btnPassenger);
            Name = "MainMenuForm";
            Text = "Menu";
            FormClosing += MainMenuForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Button btnPassenger;
        private Button btnDriver;
        private Button btnEmployee;
    }
}