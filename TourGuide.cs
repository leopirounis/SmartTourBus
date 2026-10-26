using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class TourGuide : Form
    {
        private bool isNavigatingBack = false;
        private string tourCity;
        public TourGuide(string tourCity)
        {
            InitializeComponent();
            this.tourCity = tourCity;
            if (tourCity == "Athens Tour")
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox1.Image = Properties.Resources.city_athens;

            }
            else if (tourCity == "Berlin Tour")
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox1.Image = Properties.Resources.city_berlin;
            }
            else if (tourCity == "Barcelona Tour")
            {
               pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox1.Image = Properties.Resources.city_barcelona;
            }
        }


        private void btnBack_Click(object sender, EventArgs e)
        {

            ///

        }
        private void TourGuide_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }

      
        private void btBack_Click_2(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            Passenger_Menu passengerMenu = new Passenger_Menu(tourCity);
            passengerMenu.Show();
            this.Close();
        }


    }
}
