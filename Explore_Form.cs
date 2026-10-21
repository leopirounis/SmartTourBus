using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class Explore_Form : Form
    {
        private bool isNavigatingBack = false;
        private string selectedCity;
        private string selectedsight;
        public Explore_Form(string city)
        {
            InitializeComponent();
            this.selectedCity = city;
            if (city == "Athens Tour")
            {
                panel1.BackgroundImage = Properties.Resources.athens_explore1;
                panel3.BackgroundImage = Properties.Resources.athens_explore2;
                panel4.BackgroundImage = Properties.Resources.athens_explore3;
                panel5.BackgroundImage = Properties.Resources.athens_explore4;
            }
            else if (city == "Berlin Tour")
            {
                panel1.BackgroundImage = Properties.Resources.berlin_explore1;
                panel3.BackgroundImage = Properties.Resources.berlin_explore2;
                panel4.BackgroundImage = Properties.Resources.berlin_explore3;
                panel5.BackgroundImage = Properties.Resources.berlin_explore4;

            }
            else if (city == "Barcelona Tour")
            {
                panel1.BackgroundImage = Properties.Resources.barcelona_explore1;
                panel3.BackgroundImage = Properties.Resources.barcelona_explore2;
                panel4.BackgroundImage = Properties.Resources.barcelona_explore3;
                panel5.BackgroundImage = Properties.Resources.barcelona_explore4;
            }


        }

        private void Explore_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            Application.OpenForms["Passenger_Menu"]?.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedCity == "Athens Tour")
            {
                selectedsight = "Acropolis";
            }
            else if (selectedCity == "Berlin Tour")
            {
                selectedsight = "Brandenburg_gt";
            }
            else if (selectedCity == "Barcelona Tour")
            {
                selectedsight = "La Rambla";
            }

            Locations_info form = new Locations_info(selectedCity, selectedsight);
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (selectedCity == "Athens Tour")
            {
                selectedsight = "Agora";
            }
            else if (selectedCity == "Berlin Tour")
            {
                selectedsight = "TV Tower";
            }
            else if (selectedCity == "Barcelona Tour")
            {
                selectedsight = "Paca Catalunya";
            }
            Locations_info form = new Locations_info(selectedCity, selectedsight);
            form.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedCity == "Athens Tour")
            {
                selectedsight = "Museum";
            }
            else if (selectedCity == "Berlin Tour")
            {
                selectedsight = "Museum Island";
            }
            else if (selectedCity == "Barcelona Tour")
            {
                selectedsight = "Casa Batllo";
            }
            Locations_info form = new Locations_info(selectedCity, selectedsight);
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedCity == "Athens Tour")
            {
                selectedsight = "Olympian Zeus";
            }
            else if (selectedCity == "Berlin Tour")
            {
                selectedsight = "Reichstag";
            }
            else if (selectedCity == "Barcelona Tour")
            {
                selectedsight = "Cathedral";
            }
            Locations_info form = new Locations_info(selectedCity, selectedsight);
            form.Show();
        }
    }
}
