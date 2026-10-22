using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class MainMenuForm : Form
    {
        private string currentTour;
        private bool isNavigatingBack = false;


        // Ο Constructor δέχεται την πόλη από την WelcomeForm
        public MainMenuForm(string tour)
        {
            InitializeComponent();
            currentTour = tour;
            this.Text = "Κύριο Μενού - " + currentTour;
            if (currentTour == "Athens Tour")
            {
                this.BackgroundImage = Properties.Resources.Athens_Tour;
            }
            else if (currentTour == "Berlin Tour")
            {
                this.BackgroundImage = Properties.Resources.Berlin_Tour;
            }
            else if (currentTour == "Barcelona Tour")
            {
                this.BackgroundImage = Properties.Resources.Barcelona_tour;
            }
            // Εμφάνιση του τίτλου της διαδρομής
        }

        private void btnPassenger_Click(object sender, EventArgs e)
        {
            PassengerForm passengerWin = new PassengerForm(currentTour);
            passengerWin.Show();
            this.Hide();
        }

        private void btnDriver_Click(object sender, EventArgs e)
        {
            // Περνάμε τη μεταβλητή currentTour (π.χ. "Athens Tour") στο DriverForm
            DriverForm driverWin = new DriverForm(currentTour);
            driverWin.Show();
            this.Hide();
        }


        private void btnEmployee_Click(object sender, EventArgs e)
        {
            EmployeeForm employeeWin = new EmployeeForm(currentTour);
            employeeWin.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Ενημερώνουμε το σύστημα ότι πάμε πίσω
            isNavigatingBack = true;

            // Ψάχνει αν η WelcomeForm είναι ανοιχτή κάπου στο παρασκήνιο και τη δείχνει
            Form welcome = Application.OpenForms["WelcomeForm"];
            if (welcome != null)
            {
                welcome.Show();
            }

            // Κλείνει το Main Menu
            this.Close();
        }

        private void MainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Αν ΔΕΝ πατήσαμε το Back (δηλαδή πατήσαμε το κόκκινο X)
            if (!isNavigatingBack)
            {
                // Τερματίζει οριστικά όλη την εφαρμογή
                Application.Exit();
            }
        }

    }
}
