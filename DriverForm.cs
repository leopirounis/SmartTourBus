using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class DriverForm : Form
    {
        public DriverForm()
        {
            InitializeComponent();
        }

        private void DriverForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form menu = Application.OpenForms["MainMenuForm"];
            if (menu != null)
            {
                menu.Show();
            }
            else
            {
                Application.Exit();
            }
        }

        // 1. "Αισθητήρες Οδήγησης"
        private void btnDrivingDash_Click(object sender, EventArgs e)
        {
            // Δημιουργία ενός αντικειμένου Random για την παραγωγή τυχαίου αριθμού
            Random rnd = new Random();

            // Παράγει έναν τυχαίο ακέραιο αριθμό από το 1 έως το 4
            int scenario = rnd.Next(1, 5);

            string message = "";

            // Επιλογή διαφορετικού μηνύματος ανάλογα με τον τυχαίο αριθμό
            switch (scenario)
            {
                case 1:
                    // Το αρχικό σενάριο που είχαμε
                    message = "SENSOR REPORT:\n\n" +
                              "✅ Speed and Lane: Within limits.\n\n" +
                              "☕ Warning: Fatigue detected. Consider ordering a coffee!\n\n" +
                              "🛑 Safety: Passengers are still alighting, please do not close the doors.";
                    break;

                case 2:
                    // Σενάριο: Όλα βαίνουν καλώς (Ιδανική κατάσταση)
                    message = "SENSOR REPORT:\n\n" +
                              "✅ Speed: 40 km/h (Optimal).\n\n" +
                              "✅ Lane assist: Active and stable.\n\n" +
                              "✅ Safety: All doors secured. Ready to depart.";
                    break;

                case 3:
                    // Σενάριο: Παραβίαση ορίου ταχύτητας
                    message = "SENSOR REPORT:\n\n" +
                              "⚠️ Warning: Speed limit exceeded! Please slow down.\n\n" +
                              "✅ Driver state: Alert.\n\n" +
                              "✅ Safety: Doors are safely closed.";
                    break;

                case 4:
                    // Σενάριο: Παρεκτροπή λωρίδας και κούραση
                    message = "SENSOR REPORT:\n\n" +
                              "⚠️ Warning: Lane departure detected!\n\n" +
                              "☕ System suggestion: Fatigue detected. Consider ordering a coffee.\n\n" +
                              "✅ Safety: Passengers safely seated.";
                    break;
            }

            // Εμφάνιση του επιλεγμένου τυχαίου μηνύματος
            MessageBox.Show(message, "Dash Report");
        }

        // 2. Άνοιγμα φόρμας "Κλιματισμός"
        private void btnClimateControl_Click(object sender, EventArgs e)
        {
            ClimateControlForm climateForm = new ClimateControlForm();
            climateForm.Show();
            this.Hide();
        }

        // 3. Άνοιγμα φόρμας "AI Σκούπα Ρομπότ"
        private void btnAIVacuum_Click(object sender, EventArgs e)
        {
            AIVacuumForm vacuumForm = new AIVacuumForm();
            vacuumForm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Το .Close() θα ενεργοποιήσει αυτόματα το FormClosing από πάνω
        }
    }
}
   
