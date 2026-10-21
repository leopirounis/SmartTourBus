using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class OrderManagementForm : Form
    {
        private bool isNavigatingBack = false;
        private Form previousForm;
        private string currentCity = "Athens"; // Απλά για ασφάλεια fallback

        
        // Ο βασικός constructor δέχεται υποχρεωτικά τη φόρμα και την πόλη
        public OrderManagementForm(Form callingForm, string cityTour)
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(OrderManagementForm_FormClosing_1);

            this.previousForm = callingForm;

            // Καθαρίζουμε το string (π.χ. μετατρέπουμε το "Athens Tour" σε "Athens")
            if (!string.IsNullOrEmpty(cityTour))
            {
                if (cityTour.Contains("Barcelona"))
                    this.currentCity = "Barcelona";
                else if (cityTour.Contains("Berlin"))
                    this.currentCity = "Berlin";
                else
                    this.currentCity = "Athens";
            }

            // Φορτώνουμε το σωστό μενού με βάση την πόλη που πέρασε από μπροστά
            LoadCityMenu(this.currentCity);
        }

        // Μέθοδος που αλλάζει τα κείμενα των Labels ανάλογα με την πόλη
        private void LoadCityMenu(string city)
        {
            if (City_title != null)
                City_title.Text = $"{city.ToUpper()} CAFE MENU";

            switch (city.ToLower())
            {
                case "barcelona":
                    if (label1 != null) label1.Text = "Tapas Selection (€4.50)";
                    if (label2 != null) label2.Text = "Serrano Sandwich (€3.80)";
                    if (label3 != null) label3.Text = "Churros (€3.00)";
                    if (label4 != null) label4.Text = "Empanada de Pescado (€2.50)";
                    if (label5 != null) label5.Text = "Sangria (€3.50)";
                    if (label6 != null) label6.Text = "Spanish Horchata (€2.80)";
                    if (label7 != null) label7.Text = "Espresso Cortado (€1.80)";
                    break;

                case "berlin":
                    if (label1 != null) label1.Text = "Currywurst Snack (€4.20)";
                    if (label2 != null) label2.Text = "German Pretzel (€2.00)";
                    if (label3 != null) label3.Text = "Beer (€1.20)";
                    if (label4 != null) label4.Text = "Schnitzel Roll (€4.80)";
                    if (label5 != null) label5.Text = "Club-Mate (€2.50)";
                    if (label6 != null) label6.Text = "Apple Soda (€2.20)";
                    if (label7 != null) label7.Text = "Filter Coffee (€2.00)";
                    break;

                case "athens":
                default:
                    if (label1 != null) label1.Text = "Greek Spanakopita (€2.50)";
                    if (label2 != null) label2.Text = "Traditional Koulouri (€1.00)";
                    if (label3 != null) label3.Text = "Mini Cheese Pies (€2.20)";
                    if (label4 != null) label4.Text = "Bougatsa with Cream (€2.80)";
                    if (label5 != null) label5.Text = "Freddo Espresso (€2.00)";
                    if (label6 != null) label6.Text = "Freddo Cappuccino (€2.30)";
                    if (label7 != null) label7.Text = "Greek Ice Tea (€2.00)";
                    break;
            }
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

        private void Pay_btn_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Your order for {currentCity} Cafe has been placed! It will be delivered at the next stop.",
                            "Order Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}