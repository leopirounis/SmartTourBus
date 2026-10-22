using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class EmployeeForm : Form
    {
        private bool isNavigatingBack = false;
        private string cityTour; // Η πόλη της τρέχουσας φόρμας

        // Constructor που δέχεται την πόλη
        public EmployeeForm(string cityTour)
        {
            InitializeComponent();
            this.cityTour = cityTour;
        }

        private void btnOpenRoofManagement_Click(object sender, EventArgs e)
        {
            RoofManagementForm roofForm = new RoofManagementForm();
            roofForm.Show();
            this.Hide();
        }

        // Ο κώδικας για το κουμπί προβολής παραγγελιών
        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            // Εξάγουμε καθαρό όνομα πόλης (π.χ. "Athens", "Barcelona" ή "Berlin") απο το cityTour
            string currentCity = "Athens";
            if (!string.IsNullOrEmpty(cityTour))
            {
                if (cityTour.Contains("Barcelona"))
                    currentCity = "Barcelona";
                else if (cityTour.Contains("Berlin"))
                    currentCity = "Berlin";
                else
                    currentCity = "Athens";
            }

            // Παίρνουμε MONO τις παραγγελίες αυτής της πόλης
            List<string> cityOrders = OrderStore.GetOrdersByCity(currentCity);

            if (cityOrders.Count == 0)
            {
                MessageBox.Show($"No active orders found for {currentCity}.", "Employee Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string allOrders = string.Join("\n\n===================\n\n", cityOrders);
            MessageBox.Show(allOrders, $"{currentCity} - Active Cafe Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            Application.OpenForms["MainMenuForm"]?.Show();
            this.Close();
        }

        private void EmployeeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }
    }
}