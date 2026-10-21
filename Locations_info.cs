using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class Locations_info : Form
    {
        string selectedCity;
        string selectedSight;
        public Locations_info(string city,string sight)
        {
            InitializeComponent();
            this.selectedCity = city;
            this.selectedSight = sight;
        }
    }
}
