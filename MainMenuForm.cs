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
            else if (currentTour == "Barcelona Tour") {
                this.BackgroundImage = Properties.Resources.Barcelona_tour; 
            }
            // Εμφάνιση του τίτλου της διαδρομής
        }

        private void btnPassenger_Click(object sender, EventArgs e)
        {
            PassengerForm passengerWin = new PassengerForm();
            passengerWin.Show();
            this.Hide();
        }

        private void btnDriver_Click(object sender, EventArgs e)
        {
            DriverForm driverWin = new DriverForm();
            driverWin.Show();
            this.Hide();
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            EmployeeForm employeeWin = new EmployeeForm();
            employeeWin.Show();
            this.Hide();
        }

        private void MainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Ψάχνει αν η WelcomeForm είναι ανοιχτή κάπου στο παρασκήνιο και τη δείχνει
            Form welcome = Application.OpenForms["WelcomeForm"];
            if (welcome != null)
            {
                welcome.Show();
            }
            else
            {
                // Αν για κάποιο λόγο δεν βρεθεί, κλείνει τελείως η εφαρμογή
                Application.Exit();
            }
        }
    }
}
