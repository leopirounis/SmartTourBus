namespace SmartTourBus
{
    partial class Explore_Form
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
            panel1 = new Panel();
            button2 = new Button();
            panel3 = new Panel();
            button1 = new Button();
            panel5 = new Panel();
            button4 = new Button();
            button3 = new Button();
            panel4 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(678, 337);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(92, 42);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImage = Properties.Resources.athens_explore1;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(button2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(2, 2);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(287, 134);
            panel1.TabIndex = 15;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.BackgroundImage = Properties.Resources.infoButton;
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.Location = new Point(227, 94);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(41, 34);
            button2.TabIndex = 12;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.BackgroundImage = Properties.Resources.athens_explore4;
            panel3.BackgroundImageLayout = ImageLayout.Stretch;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(button1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(293, 140);
            panel3.Margin = new Padding(2);
            panel3.Name = "panel3";
            panel3.Size = new Size(288, 134);
            panel3.TabIndex = 20;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackgroundImage = Properties.Resources.infoButton;
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(231, 92);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(50, 36);
            button1.TabIndex = 12;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Transparent;
            panel5.BackgroundImage = Properties.Resources.athens_explore2;
            panel5.BackgroundImageLayout = ImageLayout.Stretch;
            panel5.BorderStyle = BorderStyle.Fixed3D;
            panel5.Controls.Add(button4);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(293, 2);
            panel5.Margin = new Padding(2);
            panel5.Name = "panel5";
            panel5.Size = new Size(288, 134);
            panel5.TabIndex = 22;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button4.BackgroundImage = Properties.Resources.infoButton;
            button4.BackgroundImageLayout = ImageLayout.Zoom;
            button4.Location = new Point(231, 94);
            button4.Margin = new Padding(2);
            button4.Name = "button4";
            button4.Size = new Size(49, 34);
            button4.TabIndex = 12;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button3.BackgroundImage = Properties.Resources.infoButton;
            button3.BackgroundImageLayout = ImageLayout.Zoom;
            button3.Location = new Point(227, 88);
            button3.Margin = new Padding(2);
            button3.Name = "button3";
            button3.Size = new Size(41, 37);
            button3.TabIndex = 12;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Transparent;
            panel4.BackgroundImage = Properties.Resources.athens_explore3;
            panel4.BackgroundImageLayout = ImageLayout.Stretch;
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(button3);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(2, 140);
            panel4.Margin = new Padding(2);
            panel4.Name = "panel4";
            panel4.Size = new Size(287, 134);
            panel4.TabIndex = 21;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel3, 1, 1);
            tableLayoutPanel1.Controls.Add(panel5, 1, 0);
            tableLayoutPanel1.Controls.Add(panel4, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Location = new Point(94, 51);
            tableLayoutPanel1.Margin = new Padding(2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(583, 276);
            tableLayoutPanel1.TabIndex = 23;
            // 
            // Explore_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.tablet_blank;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(782, 391);
            Controls.Add(btnBack);
            Controls.Add(tableLayoutPanel1);
            DoubleBuffered = true;
            Margin = new Padding(2);
            Name = "Explore_Form";
            Text = "Explore";
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel4.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button btnBack;
        private Panel panel1;
        private Button button2;
        private Panel panel3;
        private Panel panel5;
        private Button button4;
        private Button button3;
        private Panel panel4;
        private TableLayoutPanel tableLayoutPanel1;
        private Button button1;
    }
}