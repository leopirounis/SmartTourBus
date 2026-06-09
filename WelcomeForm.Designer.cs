namespace SmartTourBus
{
    partial class WelcomeForm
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
            AthensTour = new Button();
            BerlinTour = new Button();
            BarcelonaTour = new Button();
            SuspendLayout();
            // 
            // AthensTour
            // 
            AthensTour.Font = new Font("Inter", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AthensTour.Location = new Point(194, 143);
            AthensTour.Name = "AthensTour";
            AthensTour.Size = new Size(111, 47);
            AthensTour.TabIndex = 0;
            AthensTour.Text = "Athens";
            AthensTour.UseVisualStyleBackColor = true;
            AthensTour.Click += AthensTour_Click;
            // 
            // BerlinTour
            // 
            BerlinTour.Font = new Font("Inter", 9F);
            BerlinTour.Location = new Point(194, 244);
            BerlinTour.Name = "BerlinTour";
            BerlinTour.Size = new Size(111, 47);
            BerlinTour.TabIndex = 1;
            BerlinTour.Text = "Berlin";
            BerlinTour.UseVisualStyleBackColor = true;
            BerlinTour.Click += BerlinTour_Click;
            // 
            // BarcelonaTour
            // 
            BarcelonaTour.Font = new Font("Inter", 9F);
            BarcelonaTour.Location = new Point(194, 338);
            BarcelonaTour.Name = "BarcelonaTour";
            BarcelonaTour.Size = new Size(111, 47);
            BarcelonaTour.TabIndex = 2;
            BarcelonaTour.Text = "Barcelona";
            BarcelonaTour.UseVisualStyleBackColor = true;
            BarcelonaTour.Click += BarcelonaTour_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 616);
            Controls.Add(BarcelonaTour);
            Controls.Add(BerlinTour);
            Controls.Add(AthensTour);
            Name = "WelcomeForm";
            Text = "WelcomeForm";
            FormClosing += WelcomeForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Button AthensTour;
        private Button BerlinTour;
        private Button BarcelonaTour;
    }
}
