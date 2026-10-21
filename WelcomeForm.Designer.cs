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
            btnHelp = new Button();
            SuspendLayout();
            // 
            // AthensTour
            // 
            AthensTour.Anchor = AnchorStyles.None;
            AthensTour.FlatAppearance.BorderSize = 0;
            AthensTour.FlatStyle = FlatStyle.Flat;
            AthensTour.Font = new Font("Segoe UI", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AthensTour.Location = new Point(222, 261);
            AthensTour.Name = "AthensTour";
            AthensTour.Size = new Size(126, 47);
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
            BerlinTour.Font = new Font("Segoe UI", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BerlinTour.Location = new Point(222, 348);
            BerlinTour.Name = "BerlinTour";
            BerlinTour.Size = new Size(126, 47);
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
            BarcelonaTour.Font = new Font("Segoe UI", 13.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BarcelonaTour.Location = new Point(222, 449);
            BarcelonaTour.Name = "BarcelonaTour";
            BarcelonaTour.Size = new Size(126, 47);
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
            Welcomelabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Welcomelabel.ForeColor = SystemColors.Control;
            Welcomelabel.Location = new Point(160, 164);
            Welcomelabel.Margin = new Padding(2, 0, 2, 0);
            Welcomelabel.Name = "Welcomelabel";
            Welcomelabel.Size = new Size(290, 41);
            Welcomelabel.TabIndex = 3;
            Welcomelabel.Text = "Welcome Onboard!";
            // 
            // btnHelp
            // 
            btnHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnHelp.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHelp.Location = new Point(12, 665);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(134, 45);
            btnHelp.TabIndex = 7;
            btnHelp.Text = "Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click_1;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Gemini_Generated_Image_8ynge88ynge88yng;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(575, 722);
            Controls.Add(btnHelp);
            Controls.Add(Welcomelabel);
            Controls.Add(BarcelonaTour);
            Controls.Add(BerlinTour);
            Controls.Add(AthensTour);
            DoubleBuffered = true;
            Name = "WelcomeForm";
            Text = "Welcome !";
            FormClosing += WelcomeForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AthensTour;
        private Button BerlinTour;
        private Button BarcelonaTour;
        private Label Welcomelabel;
        private Button btnHelp;
    }
}
