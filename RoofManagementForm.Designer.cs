namespace SmartTourBus
{
    partial class RoofManagementForm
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
            btnToggleWeather = new Button();
            btnToggleRoof = new Button();
            lblRoofStatus = new Label();
            lblEnergyProduction = new Label();
            lblBatteryStatus = new Label();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(366, 723);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 45);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnToggleWeather
            // 
            btnToggleWeather.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnToggleWeather.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnToggleWeather.Location = new Point(145, 415);
            btnToggleWeather.Name = "btnToggleWeather";
            btnToggleWeather.Size = new Size(236, 48);
            btnToggleWeather.TabIndex = 9;
            btnToggleWeather.Text = "weather";
            btnToggleWeather.UseVisualStyleBackColor = true;
            btnToggleWeather.Click += btnToggleWeather_Click_1;
            // 
            // btnToggleRoof
            // 
            btnToggleRoof.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnToggleRoof.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnToggleRoof.Location = new Point(145, 480);
            btnToggleRoof.Name = "btnToggleRoof";
            btnToggleRoof.Size = new Size(236, 48);
            btnToggleRoof.TabIndex = 10;
            btnToggleRoof.Text = " roof";
            btnToggleRoof.UseVisualStyleBackColor = true;
            btnToggleRoof.Click += btnToggleRoof_Click_1;
            // 
            // lblRoofStatus
            // 
            lblRoofStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblRoofStatus.BackColor = Color.Transparent;
            lblRoofStatus.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoofStatus.ForeColor = SystemColors.ControlLightLight;
            lblRoofStatus.Location = new Point(145, 315);
            lblRoofStatus.Name = "lblRoofStatus";
            lblRoofStatus.Size = new Size(247, 29);
            lblRoofStatus.TabIndex = 11;
            lblRoofStatus.Text = "lblRoofStatus";
            // 
            // lblEnergyProduction
            // 
            lblEnergyProduction.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEnergyProduction.BackColor = Color.Transparent;
            lblEnergyProduction.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEnergyProduction.ForeColor = SystemColors.ControlLightLight;
            lblEnergyProduction.Location = new Point(145, 344);
            lblEnergyProduction.Name = "lblEnergyProduction";
            lblEnergyProduction.Size = new Size(247, 53);
            lblEnergyProduction.TabIndex = 12;
            lblEnergyProduction.Text = "Loading...";
            // 
            // lblBatteryStatus
            // 
            lblBatteryStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblBatteryStatus.BackColor = Color.Transparent;
            lblBatteryStatus.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBatteryStatus.ForeColor = SystemColors.ControlLightLight;
            lblBatteryStatus.Location = new Point(145, 531);
            lblBatteryStatus.Name = "lblBatteryStatus";
            lblBatteryStatus.Size = new Size(189, 84);
            lblBatteryStatus.TabIndex = 13;
            lblBatteryStatus.Text = "Loading....";
            lblBatteryStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RoofManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.roof_management;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(508, 777);
            Controls.Add(lblBatteryStatus);
            Controls.Add(lblEnergyProduction);
            Controls.Add(lblRoofStatus);
            Controls.Add(btnToggleRoof);
            Controls.Add(btnToggleWeather);
            Controls.Add(btnBack);
            Margin = new Padding(2);
            Name = "RoofManagementForm";
            Text = "RoofManagementForm";
            ResumeLayout(false);
        }

        #endregion

        private Button btnBack;
        private Button btnToggleWeather;
        private Button btnToggleRoof;
        private Label lblRoofStatus;
        private Label lblEnergyProduction;
        private Label lblBatteryStatus;
    }
}