using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class EmployeeForm : Form
    {
        private bool isNavigatingBack = false;

        public EmployeeForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Ενημερώνουμε το σύστημα ότι επιστρέφουμε στο Main Menu
            isNavigatingBack = true;

            // Εμφανίζουμε το Κεντρικό Μενού
            Application.OpenForms["MainMenuForm"]?.Show();

            // Κλείνουμε τη φόρμα του υπαλλήλου
            this.Close();
        }

        private void EmployeeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Αν ΔΕΝ πατήσαμε το Back (δηλαδή πατήσαμε το κόκκινο X)
            if (!isNavigatingBack)
            {
                // Τερματίζεται οριστικά όλη η εφαρμογή
                Application.Exit();
            }
        }
    }
}
