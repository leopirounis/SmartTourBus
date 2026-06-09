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
        public DriverForm()
        {
            InitializeComponent();
        }

        private void DriverForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form menu = Application.OpenForms["MainMenuForm"];
            if (menu != null)
            {
                menu.Show();
            }
            else
            {
                Application.Exit();
            }
        }
    }
}
