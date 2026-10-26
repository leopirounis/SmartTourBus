namespace SmartTourBus
{
    partial class Passenger_Menu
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
            label1 = new Label();
            btnBack = new Button();
            btnAdmire_View = new Button();
            buttonLearnMore = new Button();
            buttontourg = new Button();
            buttonpassOrder = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(257, 79);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(494, 81);
            label1.TabIndex = 0;
            label1.Text = "Passenger Menu";
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(751, 516);
            btnBack.Margin = new Padding(5);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(218, 72);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnAdmire_View
            // 
            btnAdmire_View.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdmire_View.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdmire_View.Location = new Point(170, 217);
            btnAdmire_View.Margin = new Padding(5);
            btnAdmire_View.Name = "btnAdmire_View";
            btnAdmire_View.Size = new Size(239, 72);
            btnAdmire_View.TabIndex = 7;
            btnAdmire_View.Text = "Admire View";
            btnAdmire_View.UseVisualStyleBackColor = true;
            btnAdmire_View.Click += btnAIVacuum_Click;
            // 
            // buttonLearnMore
            // 
            buttonLearnMore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLearnMore.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonLearnMore.Location = new Point(530, 217);
            buttonLearnMore.Margin = new Padding(5);
            buttonLearnMore.Name = "buttonLearnMore";
            buttonLearnMore.Size = new Size(294, 84);
            buttonLearnMore.TabIndex = 8;
            buttonLearnMore.Text = "Explore Nearby";
            buttonLearnMore.UseVisualStyleBackColor = true;
            buttonLearnMore.Click += buttonLearnMore_Click;
            // 
            // buttontourg
            // 
            buttontourg.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttontourg.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttontourg.Location = new Point(170, 338);
            buttontourg.Margin = new Padding(5);
            buttontourg.Name = "buttontourg";
            buttontourg.Size = new Size(263, 84);
            buttontourg.TabIndex = 9;
            buttontourg.Text = "My Tour Guide";
            buttontourg.UseVisualStyleBackColor = true;
            buttontourg.Click += buttontourg_Click;
            // 
            // buttonpassOrder
            // 
            buttonpassOrder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonpassOrder.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonpassOrder.Location = new Point(601, 338);
            buttonpassOrder.Margin = new Padding(5);
            buttonpassOrder.Name = "buttonpassOrder";
            buttonpassOrder.Size = new Size(223, 84);
            buttonpassOrder.TabIndex = 10;
            buttonpassOrder.Text = "Eat && Drink";
            buttonpassOrder.UseVisualStyleBackColor = true;
            buttonpassOrder.Click += buttonpassOrder_Click;
            // 
            // Passenger_Menu
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bus_seat_tablet_morning_sunrise_wallpaper;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1005, 602);
            Controls.Add(label1);
            Controls.Add(buttonpassOrder);
            Controls.Add(buttontourg);
            Controls.Add(buttonLearnMore);
            Controls.Add(btnAdmire_View);
            Controls.Add(btnBack);
            DoubleBuffered = true;
            Name = "Passenger_Menu";
            Text = "Passenger_Menu";
            MouseClick += Passenger_Menu_MouseClick;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnBack;
        private Button btnAdmire_View;
        private Button buttonLearnMore;
        private Button buttontourg;
        private Button buttonpassOrder;
    }
}