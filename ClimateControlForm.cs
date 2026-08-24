using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class ClimateControlForm : Form
    {
        private bool isNavigatingBack = false;

        public ClimateControlForm()
        {
            InitializeComponent();

            // Εξασφαλίζουμε ότι το event κλεισίματος είναι συνδεδεμένο με το "Χ"
            this.FormClosing += new FormClosingEventHandler(ClimateControlForm_FormClosing);
        }

        // Ο κώδικας για το κουμπί Back
        private void btnBack_Click(object sender, EventArgs e)
        {
            // Ενημερώνουμε το σύστημα ότι πάμε πίσω
            isNavigatingBack = true;

            // Εμφανίζουμε το ταμπλό του οδηγού
            Application.OpenForms["DriverForm"]?.Show();

            // Κλείνουμε τη φόρμα του κλιματισμού
            this.Close();
        }

        // Ο κώδικας για το κλείσιμο από το κόκκινο "Χ"
        private void ClimateControlForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Αν ΔΕΝ πατήσαμε το Back (δηλαδή πατήσαμε το κόκκινο X)
            if (!isNavigatingBack)
            {
                // Κλείνει εντελώς όλη η εφαρμογή και δεν μένει τίποτα στο παρασκήνιο
                Application.Exit();
            }
        }
    }
}
