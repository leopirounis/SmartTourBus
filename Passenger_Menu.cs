using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class Passenger_Menu : Form
    {
        private bool isNavigatingBack = false;
        private string tourCity;
        public Passenger_Menu(string tourCity)
        {
            InitializeComponent();
            this.tourCity = tourCity;
        }

        private void btnAIVacuum_Click(object sender, EventArgs e)
        {
            btnAdmire_View.Hide();
            buttonLearnMore.Hide();
            buttontourg.Hide();
            buttonpassOrder.Hide();
            label1.Hide();
            if (tourCity == "Athens Tour")
            {
                this.BackgroundImage = Properties.Resources.bus_seat_athens;

            }
            else if (tourCity == "Berlin Tour")
            {
                this.BackgroundImage = Properties.Resources.bus_seat_berlin;
            }
            else if (tourCity == "Barcelona Tour")
            {
                this.BackgroundImage = Properties.Resources.bus_seat_barcelona;
            }
        }

        private void Passenger_Menu_MouseClick(object sender, MouseEventArgs e)
        {
            if (this.BackgroundImage != Properties.Resources.bus_seat_tablet_morning_sunrise_wallpaper)
            {

                int targetX = 112;
                int targetY = 124;
                int tolerance = 500; // how many pixels off still counts as a hit

                if (Math.Abs(e.X - targetX) <= tolerance &&
                    Math.Abs(e.Y - targetY) <= tolerance)
                {
                    this.BackgroundImage = Properties.Resources.bus_seat_tablet_morning_sunrise_wallpaper;
                    btnAdmire_View.Show();
                    buttonLearnMore.Show();
                    buttontourg.Show();
                    buttonpassOrder.Show();
                    label1.Show();
                }


            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;

            // Εμφανίζουμε το Κεντρικό Μενού
            Application.OpenForms["MainMenuForm"]?.Show();


            this.Close();
        }

        private void buttonLearnMore_Click(object sender, EventArgs e)
        {
            Explore_Form explore = new Explore_Form(tourCity);
            explore.Show();
            this.Hide();
        }

        private void buttonpassOrder_Click(object sender, EventArgs e)
        {
            OrderManagementForm orderForm = new OrderManagementForm(this, tourCity, "Passenger");
            orderForm.Show();
            this.Hide();
        }

        private void buttontourg_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You are about to exit the bus. Please ensure you take all your belongings.", "Tour Starting", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TourGuide tourGuideForm = new TourGuide(tourCity);
            tourGuideForm.Show();
            this.Close();
        }
    }



}
