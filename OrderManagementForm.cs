using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class OrderManagementForm : Form
    {
        private bool isNavigatingBack = false;
        private Form previousForm;
        private string currentCity = "Athens"; // Fallback πόλη

        // Πίνακας για τις τιμές των 7 προϊόντων της τρέχουσας πόλης
        private double[] itemPrices = new double[7];
        private string userRole = "Passenger"; // Fallback ρόλος

        // Τροποποιημένος constructor που δέχεται και τον ρόλο
        public OrderManagementForm(Form callingForm, string cityTour, string role = "Passenger")
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(OrderManagementForm_FormClosing_1);
            this.previousForm = callingForm;
            this.userRole = role;

            if (!string.IsNullOrEmpty(cityTour))
            {
                if (cityTour.Contains("Barcelona"))
                    this.currentCity = "Barcelona";
                else if (cityTour.Contains("Berlin"))
                    this.currentCity = "Berlin";
                else
                    this.currentCity = "Athens";
            }

            // 1. Φόρτωση μενού & τιμών
            LoadCityMenu(this.currentCity);

            // 2. Σύνδεση των CheckBoxes με το κοινό event υπολογισμού
            RegisterCheckboxEvents();

            // 3. Αρχικός υπολογισμός (€0.00)
            CalculateTotal();
        }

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

                    itemPrices = new double[] { 4.50, 3.80, 3.00, 2.50, 3.50, 2.80, 1.80 };
                    break;

                case "berlin":
                    if (label1 != null) label1.Text = "Currywurst Snack (€4.20)";
                    if (label2 != null) label2.Text = "German Pretzel (€2.00)";
                    if (label3 != null) label3.Text = "Beer (€1.20)";
                    if (label4 != null) label4.Text = "Schnitzel Roll (€4.80)";
                    if (label5 != null) label5.Text = "Club-Mate (€2.50)";
                    if (label6 != null) label6.Text = "Apple Soda (€2.20)";
                    if (label7 != null) label7.Text = "Filter Coffee (€2.00)";

                    itemPrices = new double[] { 4.20, 2.00, 1.20, 4.80, 2.50, 2.20, 2.00 };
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

                    itemPrices = new double[] { 2.50, 1.00, 2.20, 2.80, 2.00, 2.30, 2.00 };
                    break;
            }
        }


        // Συνδέουμε αυτόματα τα checkbox0 έως checkbox6 στο event
        private void RegisterCheckboxEvents()
        {
            for (int i = 0; i <= 6; i++)
            {
                CheckBox cb = this.Controls.Find($"checkbox{i}", true)[0] as CheckBox;
                if (cb != null)
                {
                    cb.CheckedChanged -= CheckBox_CheckedChanged;
                    cb.CheckedChanged += CheckBox_CheckedChanged;
                }
            }
        }

        // Event που καλείται κάθε φορά που αλλάζει κάποιο CheckBox
        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // Υπολογισμός συνολικού ποσού βάσει των checkbox0 - checkbox6
        private void CalculateTotal()
        {
            double total = 0.0;

            for (int i = 0; i <= 6; i++)
            {
                Control[] found = this.Controls.Find($"checkbox{i}", true);
                if (found.Length > 0 && found[0] is CheckBox cb && cb.Checked)
                {
                    total += itemPrices[i];
                }
            }

            // Ενημέρωση του κειμένου στο κουμπί πληρωμής
            if (Pay_btn != null)
            {
                Pay_btn.Text = total > 0 ? $"Pay Now (€{total})" : "Place Order";
            }
        }

        private void Pay_btn_Click(object sender, EventArgs e)
        {
            double total = 0.0;
            string orderedItems = "";

            // Λίστα για τα ονόματα των labels ανάλογα με την πόλη (ή παίρνουμε απευθείας τα Texts των Labels)
            CheckBox[] checkBoxes = new CheckBox[7];
            Label[] labels = new Label[] { label1, label2, label3, label4, label5, label6, label7 };

            for (int i = 0; i <= 6; i++)
            {
                Control[] found = this.Controls.Find($"checkbox{i}", true);
                if (found.Length > 0 && found[0] is CheckBox cb && cb.Checked)
                {
                    total += itemPrices[i];
                    if (labels[i] != null)
                    {
                        orderedItems += $"\n   - {labels[i].Text}";
                    }
                }
            }

            if (total == 0)
            {
                MessageBox.Show("Please select at least one item from the menu!", "No Items Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Δημιουργία πλήρους αναφοράς παραγγελίας
            string fullOrderDetails = $"Role: {userRole}\nCity: {currentCity}\nItems:{orderedItems}\nTotal: €{total:F2}";

            // Αποθήκευση της παραγγελίας στο OrderStore
            OrderStore.Orders.Add(fullOrderDetails);

            MessageBox.Show($"Your order for {currentCity} Cafe has been placed successfully!",
                            "Order Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;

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

        private void OrderManagementForm_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}