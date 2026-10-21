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
        // Flag για να ξέρουμε αν αλλάζουμε φόρμα ή αν κλείνουμε τελείως την εφαρμογή
        private bool isNavigating = false;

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
            isNavigating = true; // Σημαδεύουμε ότι φεύγουμε σωστά για άλλη φόρμα
            MainMenuForm menu = new MainMenuForm(selectedTour);
            menu.Show();
            this.Hide(); // Κρύβει την WelcomeForm
        }

        private void btnHelp_Click_1(object sender, EventArgs e)
        {
            isNavigating = true; // Σημαδεύουμε ότι πηγαίνουμε στο Help
            HelpForm helpForm = new HelpForm(this);
            helpForm.Show();
            this.Hide();
        }

        private void WelcomeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Αν ΔΕΝ πηγαίνουμε σε άλλη φόρμα (δηλαδή πατήθηκε το κόκκινο X), κλείσε τα πάντα!
            if (!isNavigating)
            {
                Application.Exit();
            }
        }
    }
}