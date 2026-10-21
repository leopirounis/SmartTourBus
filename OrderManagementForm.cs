using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class OrderManagementForm : Form
    {
        private bool isNavigatingBack = false;
        private Form previousForm; // Αποθηκεύει τη φόρμα που άνοιξε τις παραγγελίες

        // Constructor χωρίς παράμετρο 
        public OrderManagementForm()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(OrderManagementForm_FormClosing_1);
        }

        // Overloaded Constructor που δέχεται την προηγούμενη φόρμα
        public OrderManagementForm(Form callingForm) : this()
        {
            this.previousForm = callingForm;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;

            // Επιστροφή στην προηγούμενη φόρμα αν υπάρχει, αλλιώς στο MainMenuForm
            if (previousForm != null && !previousForm.IsDisposed)
            {
                previousForm.Show();
            }
            else
            {
                Application.OpenForms["MainMenuForm"]?.Show();
            }

            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void OrderManagementForm_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }
    }
}