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
            this.FormClosing += new FormClosingEventHandler(EmployeeForm_FormClosing);
        }

        // Κουμπί για άνοιγμα της διαχείρισης οροφής & ενέργειας
        private void btnOpenRoofManagement_Click(object sender, EventArgs e)
        {
            RoofManagementForm roofForm = new RoofManagementForm();
            roofForm.Show();
            this.Hide();
        }

        // Κουμπί για αποδοχή παραγγελιών από καφετέριες
        private void btnReceiveOrder_Click(object sender, EventArgs e)
        {
            OrderManagementForm orderForm = new OrderManagementForm();
            orderForm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            Application.OpenForms["MainMenuForm"]?.Show();
            this.Close();
        }

        private void EmployeeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }
    }
}