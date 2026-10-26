namespace SmartTourBus
{
    partial class TourGuide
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
            components = new System.ComponentModel.Container();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel1 = new Panel();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            comboBox1 = new ComboBox();
            StopsLabel = new Label();
            checkBox1 = new CheckBox();
            listBox1 = new ListBox();
            Culturallabel1 = new Label();
            Discoverlabel1 = new Label();
            btnBack = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(56, 33);
            panel1.Name = "panel1";
            panel1.Size = new Size(778, 440);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.Controls.Add(pictureBox1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(316, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(462, 440);
            panel3.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(6, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(429, 411);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            // 
            // panel2
            // 
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(StopsLabel);
            panel2.Controls.Add(checkBox1);
            panel2.Controls.Add(listBox1);
            panel2.Controls.Add(Culturallabel1);
            panel2.Controls.Add(Discoverlabel1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(316, 440);
            panel2.TabIndex = 0;
            // 
            // comboBox1
            // 
            comboBox1.AllowDrop = true;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(3, 383);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(242, 40);
            comboBox1.TabIndex = 5;
            comboBox1.Text = "Find a  Bus Stop";
            // 
            // StopsLabel
            // 
            StopsLabel.AutoSize = true;
            StopsLabel.Font = new Font("Segoe UI Historic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StopsLabel.Location = new Point(12, 328);
            StopsLabel.Name = "StopsLabel";
            StopsLabel.Size = new Size(211, 45);
            StopsLabel.TabIndex = 4;
            StopsLabel.Text = "Nearby Stops";
            StopsLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(12, 273);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(269, 36);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Include Wine && Dine";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(3, 126);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(290, 132);
            listBox1.TabIndex = 2;
            // 
            // Culturallabel1
            // 
            Culturallabel1.AutoSize = true;
            Culturallabel1.Font = new Font("Segoe UI Historic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Culturallabel1.Location = new Point(3, 67);
            Culturallabel1.Name = "Culturallabel1";
            Culturallabel1.Size = new Size(206, 45);
            Culturallabel1.TabIndex = 1;
            Culturallabel1.Text = "Cultural Sites";
            Culturallabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Discoverlabel1
            // 
            Discoverlabel1.AutoSize = true;
            Discoverlabel1.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Discoverlabel1.Location = new Point(26, 12);
            Discoverlabel1.Name = "Discoverlabel1";
            Discoverlabel1.Size = new Size(267, 45);
            Discoverlabel1.TabIndex = 0;
            Discoverlabel1.Text = "Discover Nearby\r\n";
            Discoverlabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(664, 481);
            btnBack.Margin = new Padding(5);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(215, 54);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btBack_Click_2;
            // 
            // timer1
            // 
            timer1.Interval = 25;
            timer1.Tick += timer1_Tick;
            // 
            // TourGuide
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bare_tablet;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(893, 543);
            Controls.Add(btnBack);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "TourGuide";
            Text = "TourGuide";
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        private void btnBack_Click_2(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panel1;
        private Button btnBack;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label Culturallabel1;
        private Label Discoverlabel1;
        private ComboBox comboBox1;
        private Label StopsLabel;
        private CheckBox checkBox1;
        private ListBox listBox1;
        private System.Windows.Forms.Timer timer1;
    }
}