using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void AthensTour_Click(object sender, EventArgs e)
        {
            OpenMainMenu("Athens Tour");

        }
        private void BerlinTour_Click(object sender, EventArgs e)
        {
            OpenMainMenu("Berlin Tour");
        }
        private void BarcelonaTour_Click(object sender, EventArgs e)
        {
            OpenMainMenu("Barcelona Tour");
        }

        // Βοηθητική μέθοδος που ανοίγει το Κύριο Μενού μεταφέροντας το όνομα της πόλης
        private void OpenMainMenu(string selectedTour)
        {
            MainMenuForm menu = new MainMenuForm(selectedTour);
            menu.Show();
            this.Hide(); // Κρύβει την WelcomeForm
        }

        private void WelcomeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
