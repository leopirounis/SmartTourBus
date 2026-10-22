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
 
            Locations_info form = new Locations_info(selectedCity,0);
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
         
            Locations_info form = new Locations_info(selectedCity,1);
            form.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
          
            Locations_info form = new Locations_info(selectedCity, 2);
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Locations_info form = new Locations_info(selectedCity, 3);
            form.Show();
        }
    }
}
