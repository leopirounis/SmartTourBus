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
            Welcomelabel = new Label();
            SuspendLayout();
            // 
            // AthensTour
            // 
            AthensTour.Anchor = AnchorStyles.None;
            AthensTour.FlatAppearance.BorderSize = 0;
            AthensTour.FlatStyle = FlatStyle.Flat;
            AthensTour.Font = new Font("Microsoft Sans Serif", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AthensTour.Location = new Point(361, 417);
            AthensTour.Margin = new Padding(5);
            AthensTour.Name = "AthensTour";
            AthensTour.Size = new Size(204, 75);
            AthensTour.TabIndex = 0;
            AthensTour.Text = "Athens";
            AthensTour.UseVisualStyleBackColor = true;
            AthensTour.Click += AthensTour_Click;
            // 
            // BerlinTour
            // 
            BerlinTour.Anchor = AnchorStyles.None;
            BerlinTour.FlatAppearance.BorderSize = 0;
            BerlinTour.FlatStyle = FlatStyle.Flat;
            BerlinTour.Font = new Font("Microsoft Sans Serif", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BerlinTour.Location = new Point(361, 556);
            BerlinTour.Margin = new Padding(5);
            BerlinTour.Name = "BerlinTour";
            BerlinTour.Size = new Size(204, 75);
            BerlinTour.TabIndex = 1;
            BerlinTour.Text = "Berlin";
            BerlinTour.UseVisualStyleBackColor = true;
            BerlinTour.Click += BerlinTour_Click;
            // 
            // BarcelonaTour
            // 
            BarcelonaTour.Anchor = AnchorStyles.None;
            BarcelonaTour.FlatAppearance.BorderSize = 0;
            BarcelonaTour.FlatStyle = FlatStyle.Flat;
            BarcelonaTour.Font = new Font("Microsoft Sans Serif", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BarcelonaTour.Location = new Point(361, 719);
            BarcelonaTour.Margin = new Padding(5);
            BarcelonaTour.Name = "BarcelonaTour";
            BarcelonaTour.Size = new Size(204, 75);
            BarcelonaTour.TabIndex = 2;
            BarcelonaTour.Text = "Barcelona";
            BarcelonaTour.UseVisualStyleBackColor = true;
            BarcelonaTour.Click += BarcelonaTour_Click;
            // 
            // Welcomelabel
            // 
            Welcomelabel.Anchor = AnchorStyles.None;
            Welcomelabel.AutoSize = true;
            Welcomelabel.BackColor = Color.Transparent;
            Welcomelabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Welcomelabel.ForeColor = SystemColors.Control;
            Welcomelabel.Location = new Point(260, 262);
            Welcomelabel.Name = "Welcomelabel";
            Welcomelabel.Size = new Size(454, 55);
            Welcomelabel.TabIndex = 3;
            Welcomelabel.Text = "Welcome Onboard!";
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Gemini_Generated_Image_8ynge88ynge88yng;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(935, 1156);
            Controls.Add(Welcomelabel);
            Controls.Add(BarcelonaTour);
            Controls.Add(BerlinTour);
            Controls.Add(AthensTour);
            DoubleBuffered = true;
            Margin = new Padding(5);
            Name = "WelcomeForm";
            Text = "WelcomeForm";
            FormClosing += WelcomeForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AthensTour;
        private Button BerlinTour;
        private Button BarcelonaTour;
        private Label Welcomelabel;
    }
}
