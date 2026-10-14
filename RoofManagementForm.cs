using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class RoofManagementForm : Form
    {
        private bool isNavigatingBack = false;

        private bool isRaining = false;
        private bool isRoofOpen = false;
        private int batteryLevel = 85;

        // Χρησιμοποιούμε πλήρες namespace για να αποφύγουμε την ασάφεια 
        private System.Windows.Forms.Timer energyTimer;
        private Random rand = new Random();

        public RoofManagementForm()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(RoofManagementForm_FormClosing);

            // Timer για real-time ενημέρωση ενέργειας
            energyTimer = new System.Windows.Forms.Timer();
            energyTimer.Interval = 3000;
            energyTimer.Tick += EnergyTimer_Tick;
            energyTimer.Start();

            UpdateDashboardUI();
        }

        private void EnergyTimer_Tick(object sender, EventArgs e)
        {
            int pvProduction = isRaining ? rand.Next(5, 15) : rand.Next(40, 66);
            if (isRoofOpen) pvProduction -= 10;
            if (pvProduction < 0) pvProduction = 0;

            int busConsumption = rand.Next(20, 35);

            if (pvProduction > busConsumption) batteryLevel += 1;
            else if (pvProduction < busConsumption) batteryLevel -= 1;

            if (batteryLevel > 100) batteryLevel = 100;
            if (batteryLevel < 0) batteryLevel = 0;

            
            if (lblEnergyProduction != null)
                lblEnergyProduction.Text = $"PV: {pvProduction}kW | Cons: {busConsumption}kW";

            if (lblBatteryStatus != null)
            {
                lblBatteryStatus.Text = $"Battery: {batteryLevel}%";
                lblBatteryStatus.ForeColor = batteryLevel > 30 ? Color.LightGreen : Color.Red;
            }
        }


        private void UpdateDashboardUI()
        {
            if (btnToggleRoof != null)
                btnToggleRoof.Text = isRoofOpen ? "🔼 Roof: OPEN" : "🔽 Roof: CLOSED";

            if (btnToggleWeather != null)
                btnToggleWeather.Text = isRaining ? "🌧️ Rain" : "⛅ Sunny";

            if (lblRoofStatus != null)
                lblRoofStatus.Text = isRoofOpen ? "Roof Open" : "Roof Closed";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            if (energyTimer != null) energyTimer.Stop();
            Application.OpenForms["EmployeeForm"]?.Show();
            this.Close();
        }

        private void RoofManagementForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }

        private void btnToggleWeather_Click_1(object sender, EventArgs e)
        {
            isRaining = !isRaining;

            if (isRaining)
            {
                if (btnToggleWeather != null) btnToggleWeather.Text = "🌧️ Rain";
                if (isRoofOpen)
                {
                    isRoofOpen = false;
                    if (btnToggleRoof != null) btnToggleRoof.Text = "🔽 Roof: CLOSED";
                    if (lblRoofStatus != null)
                    {
                        lblRoofStatus.Text = "Rain! Auto closed";
                        lblRoofStatus.ForeColor = Color.Orange;
                    }
                }
                else
                {
                    if (lblRoofStatus != null)
                    {
                        lblRoofStatus.Text = "Rain: Low PV";
                        lblRoofStatus.ForeColor = Color.LightSkyBlue;
                    }
                }
            }
            else
            {
                if (btnToggleWeather != null) btnToggleWeather.Text = "⛅ Sunny";
                if (lblRoofStatus != null)
                {
                    lblRoofStatus.Text = "Sunny: Optimal PV";
                    lblRoofStatus.ForeColor = Color.White;
                }
            }
        }


        private void btnToggleRoof_Click_1(object sender, EventArgs e)
        {
            if (isRaining && !isRoofOpen)
            {
                MessageBox.Show("Cannot open the roof while it is raining!", "Weather Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isRoofOpen = !isRoofOpen;
            UpdateDashboardUI();
        }
    }
}