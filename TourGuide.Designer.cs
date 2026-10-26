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
            panel1.Location = new Point(34, 21);
            panel1.Margin = new Padding(2, 2, 2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(479, 275);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.Controls.Add(pictureBox1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(194, 0);
            panel3.Margin = new Padding(2, 2, 2, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(285, 275);
            panel3.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(4, 8);
            pictureBox1.Margin = new Padding(2, 2, 2, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(264, 257);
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
            panel2.Margin = new Padding(2, 2, 2, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(194, 275);
            panel2.TabIndex = 0;
            // 
            // comboBox1
            // 
            comboBox1.AllowDrop = true;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(2, 239);
            comboBox1.Margin = new Padding(2, 2, 2, 2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(150, 28);
            comboBox1.TabIndex = 5;
            comboBox1.Text = "Find a  Bus Stop";
            // 
            // StopsLabel
            // 
            StopsLabel.AutoSize = true;
            StopsLabel.Font = new Font("Segoe UI Historic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StopsLabel.Location = new Point(7, 205);
            StopsLabel.Margin = new Padding(2, 0, 2, 0);
            StopsLabel.Name = "StopsLabel";
            StopsLabel.Size = new Size(131, 28);
            StopsLabel.TabIndex = 4;
            StopsLabel.Text = "Nearby Stops";
            StopsLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(7, 171);
            checkBox1.Margin = new Padding(2, 2, 2, 2);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(168, 24);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Include Wine && Dine";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(2, 79);
            listBox1.Margin = new Padding(2, 2, 2, 2);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(180, 84);
            listBox1.TabIndex = 2;
            // 
            // Culturallabel1
            // 
            Culturallabel1.AutoSize = true;
            Culturallabel1.Font = new Font("Segoe UI Historic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Culturallabel1.Location = new Point(2, 42);
            Culturallabel1.Margin = new Padding(2, 0, 2, 0);
            Culturallabel1.Name = "Culturallabel1";
            Culturallabel1.Size = new Size(126, 28);
            Culturallabel1.TabIndex = 1;
            Culturallabel1.Text = "Cultural Sites";
            Culturallabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Discoverlabel1
            // 
            Discoverlabel1.AutoSize = true;
            Discoverlabel1.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Discoverlabel1.Location = new Point(16, 8);
            Discoverlabel1.Margin = new Padding(2, 0, 2, 0);
            Discoverlabel1.Name = "Discoverlabel1";
            Discoverlabel1.Size = new Size(171, 28);
            Discoverlabel1.TabIndex = 0;
            Discoverlabel1.Text = "Discover Nearby\r\n";
            Discoverlabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(409, 301);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(132, 34);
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
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bare_tablet;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(550, 339);
            Controls.Add(btnBack);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Margin = new Padding(2, 2, 2, 2);
            Name = "TourGuide";
            Text = "Tour Guide";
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