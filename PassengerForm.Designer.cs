namespace SmartTourBus
{
    partial class PassengerForm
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
            title = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            btnBack = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // title
            // 
            title.Anchor = AnchorStyles.Top;
            title.BackColor = Color.Transparent;
            title.BorderStyle = BorderStyle.FixedSingle;
            title.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title.ForeColor = Color.MidnightBlue;
            title.Location = new Point(-6, 4);
            title.Margin = new Padding(5, 0, 5, 0);
            title.Name = "title";
            title.Size = new Size(1312, 116);
            title.TabIndex = 9;
            title.Text = "Please select your seat!";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SlateGray;
            label1.Location = new Point(227, 120);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(797, 57);
            label1.TabIndex = 10;
            label1.Text = "*Tap on any available seat to choose it";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Image = Properties.Resources.Bus_seating;
            pictureBox1.Location = new Point(170, 180);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(974, 433);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(1047, 634);
            btnBack.Margin = new Padding(5);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(218, 72);
            btnBack.TabIndex = 12;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(752, 634);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(255, 72);
            button1.TabIndex = 13;
            button1.Text = "Confirm Seat";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // PassengerForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(1300, 720);
            Controls.Add(button1);
            Controls.Add(btnBack);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(title);
            Margin = new Padding(5);
            Name = "PassengerForm";
            Text = "PassengerForm";
            FormClosing += PassengerForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label title;
        private Label label1;
        private PictureBox pictureBox1;
        private Button btnBack;
        private Button button1;
    }
}