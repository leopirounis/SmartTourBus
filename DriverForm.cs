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
        private bool isNavigatingBack = false;
        private string cityTour;
        public DriverForm(string cityTour)
        {
            InitializeComponent();
            this.cityTour = cityTour;

            // Επιλογή της σωστής εικόνας από τα Resources με βάση το cityTour
            if (cityTour == "Athens Tour")
            {
                this.BackgroundImage = Properties.Resources.athens_dash;
            }
            else if (cityTour == "Berlin Tour")
            {
                this.BackgroundImage = Properties.Resources.berlin_dash;
            }
            else if (cityTour == "Barcelona Tour")
            {
                this.BackgroundImage = Properties.Resources.barcelona_dash;
            }

            // Δυναμική προσαρμογή μεγέθους ώστε να καλύπτει όλο το παράθυρο
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }




        private void DriverForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Αν ΔΕΝ πατήσαμε το Back (δηλαδή πατήσαμε το κόκκινο X)
            if (!isNavigatingBack)
            {
                // Κλείνει εντελώς όλη η εφαρμογή
                Application.Exit();
            }
        }

        // 1. "Αισθητήρες Οδήγησης"
        private void btnDrivingDash_Click(object sender, EventArgs e)
        {
            // Δημιουργία ενός αντικειμένου Random για την παραγωγή τυχαίου αριθμού
            Random rnd = new Random();
            int scenario = rnd.Next(1, 5);

            // Δημιουργία της δικής μας, προσαρμοσμένης φόρμας αναφοράς
            AlertForm customAlert = new AlertForm(scenario);

            // Το ShowDialog() σταματάει την οθόνη από πίσω και πετάει τη φόρμα σαν κανονικό MessageBox!
            customAlert.ShowDialog();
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
            // Ενημερώνουμε το σύστημα ότι πάμε πίσω στο Κεντρικό Μενού
            isNavigatingBack = true;

            // Εμφανίζουμε το Κεντρικό Μενού
            Application.OpenForms["MainMenuForm"]?.Show();

            // Κλείνουμε το ταμπλό του οδηγού
            this.Close();
        }

        private void btnDriverOrder_Click(object sender, EventArgs e)
        {
            // Υποθέτουμε ότι η μεταβλητή cityTour περιέχει "Athens Tour", "Barcelona Tour" ή "Berlin Tour"
            string city = this.cityTour; // ή π.χ. "Barcelona Tour" ανάλογα με την επιλογή του χρήστη

            OrderManagementForm orderForm = new OrderManagementForm(this, cityTour, "Driver");
            orderForm.Show();
            this.Hide();

        }
    }
}
   
