namespace SmartTourBus
{
    partial class ClimateControlForm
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
            btnCooling = new Button();
            btnHeating = new Button();
            btnEcoMode = new Button();
            lblSystems = new Label();
            lblEcoFeedback = new Label();
            cabin_air_label = new Label();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(787, 546);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 45);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnCooling
            // 
            btnCooling.Anchor = AnchorStyles.None;
            btnCooling.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCooling.Location = new Point(458, 93);
            btnCooling.Name = "btnCooling";
            btnCooling.Size = new Size(197, 45);
            btnCooling.TabIndex = 7;
            btnCooling.Text = "❄️ ";
            btnCooling.UseVisualStyleBackColor = true;
            btnCooling.Click += btnCooling_Click;
            // 
            // btnHeating
            // 
            btnHeating.Anchor = AnchorStyles.None;
            btnHeating.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHeating.Location = new Point(458, 144);
            btnHeating.Name = "btnHeating";
            btnHeating.Size = new Size(197, 45);
            btnHeating.TabIndex = 8;
            btnHeating.Text = "🔥 ";
            btnHeating.UseVisualStyleBackColor = true;
            btnHeating.Click += btnHeating_Click;
            // 
            // btnEcoMode
            // 
            btnEcoMode.Anchor = AnchorStyles.None;
            btnEcoMode.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEcoMode.Location = new Point(661, 93);
            btnEcoMode.Name = "btnEcoMode";
            btnEcoMode.Size = new Size(141, 96);
            btnEcoMode.TabIndex = 9;
            btnEcoMode.Text = "🌱 ";
            btnEcoMode.UseVisualStyleBackColor = true;
            btnEcoMode.Click += btnEcoMode_Click;
            // 
            // lblSystems
            // 
            lblSystems.Anchor = AnchorStyles.None;
            lblSystems.BackColor = Color.Transparent;
            lblSystems.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSystems.ForeColor = Color.Aqua;
            lblSystems.Location = new Point(336, 127);
            lblSystems.Name = "lblSystems";
            lblSystems.Size = new Size(116, 25);
            lblSystems.TabIndex = 10;
            lblSystems.Text = "lblSystems";
            // 
            // lblEcoFeedback
            // 
            lblEcoFeedback.Anchor = AnchorStyles.None;
            lblEcoFeedback.BackColor = Color.Transparent;
            lblEcoFeedback.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEcoFeedback.ForeColor = SystemColors.ButtonFace;
            lblEcoFeedback.Location = new Point(233, 238);
            lblEcoFeedback.Name = "lblEcoFeedback";
            lblEcoFeedback.Size = new Size(557, 135);
            lblEcoFeedback.TabIndex = 11;
            lblEcoFeedback.Text = "lblEcoFeedback";
            // 
            // cabin_air_label
            // 
            cabin_air_label.Anchor = AnchorStyles.None;
            cabin_air_label.BackColor = Color.Transparent;
            cabin_air_label.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cabin_air_label.ForeColor = Color.Aqua;
            cabin_air_label.Location = new Point(370, 162);
            cabin_air_label.Name = "cabin_air_label";
            cabin_air_label.Size = new Size(82, 32);
            cabin_air_label.TabIndex = 12;
            cabin_air_label.Text = "Optimal";
            cabin_air_label.Click += label1_Click;
            // 
            // ClimateControlForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.climate_control;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(933, 603);
            Controls.Add(cabin_air_label);
            Controls.Add(lblEcoFeedback);
            Controls.Add(lblSystems);
            Controls.Add(btnEcoMode);
            Controls.Add(btnHeating);
            Controls.Add(btnCooling);
            Controls.Add(btnBack);
            Name = "ClimateControlForm";
            Text = "Climate Control";
            FormClosing += ClimateControlForm_FormClosing;
            Load += ClimateControlForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnBack;
        private Button btnCooling;
        private Button btnHeating;
        private Button btnEcoMode;
        private Label lblSystems;
        private Label lblEcoFeedback;
        private Label cabin_air_label;
    }
}