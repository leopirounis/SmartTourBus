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
        public TicketForm(string cityTour, string seatId)
        {
            InitializeComponent();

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
    }
}
