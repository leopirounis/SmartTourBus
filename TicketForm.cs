using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class TicketForm : Form
    {
        private string cityTour; 
        private bool isNextButtonClicked = false; 
        public TicketForm(string cityTour, string seatId)
        {
            InitializeComponent();
            this.cityTour = cityTour;
            // Επιλογή της σωστής εικόνας από τα Resources με βάση το cityTour
            if (cityTour == "Athens Tour")
            {
                this.BackgroundImage = Properties.Resources.athens_ticket;
            }
            else if (cityTour == "Berlin Tour")
            {
                this.BackgroundImage = Properties.Resources.berlin_ticket;
            }
            else if (cityTour == "Barcelona Tour")
            {
                this.BackgroundImage = Properties.Resources.new_barcelona_ticket;
            }

            // Δυναμική προσαρμογή μεγέθους ώστε να καλύπτει όλο το παράθυρο
            this.BackgroundImageLayout = ImageLayout.Stretch;
            label1.Text = seatId;
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Passenger_Menu passengerMenu = new Passenger_Menu(cityTour);
            passengerMenu.Show();
            this.Close();
           this.Dispose();
            isNextButtonClicked = true;
        }

        private void Ticket_FormClose(object sender, FormClosingEventArgs e)
        {
           this.Dispose();
            if (!isNextButtonClicked)
            {
                Application.Exit();
            }
        }

    }
}
