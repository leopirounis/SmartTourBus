using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class HelpForm : Form
    {
        private bool isNavigatingBack = false;
        private Form previousForm;

        public HelpForm()
        {
            InitializeComponent();
            LoadGeneralHelp(); // Προεπιλεγμένες γενικές οδηγίες
        }

        public HelpForm(Form callingForm) : this()
        {
            this.previousForm = callingForm;
        }

        // 1. Γενικές Οδηγίες 
        private void btnGeneralHelp_Click(object sender, EventArgs e)
        {
            LoadGeneralHelp();
        }

        private void LoadGeneralHelp()
        {
            SetHelpText(
                "🚌 SMART TOUR BUS - GENERAL GUIDE\n" +
                "• Welcome Screen: Select your preferred city tour (Athens, Berlin, or Barcelona) to initialize the journey.\n" +
                "• Navigation: Use the 'Back' buttons on each screen to return safely to your previous view.\n" +
                "• Exit: Closing any main window safely handles application termination."
            );
        }

        // 2. Οδηγίες για τον Οδηγό 
        private void btnDriverHelp_Click(object sender, EventArgs e)
        {
            SetHelpText(
                "👨‍ DRIVER VIEW AND CONTROLS\n" +
                "• Driving Sensors & Alerts: Click the driving dashboard to trigger real-time road scenario popups.\n" +
                "• Climate Control: Manage the bus temperature and air conditioning systems.\n" +
                "• AI Robot Vacuum: Monitor and control the automated floor cleaning system.\n" +
                "• Orders: Access the cafe menu to place quick refreshments directly from the driver seat."
            );
        }

        // 3. Οδηγίες για τον Επιβάτη  
        private void btnPassengerHelp_Click(object sender, EventArgs e)
        {
            SetHelpText(
                "💺 PASSENGER AND CAFE ORDERS\n" +
                "• Passenger Menu: Explore city attractions, book tickets, and view tour details.\n" +
                "• Cafe Orders: Choose local snacks & drinks (Tapas, Pretzels, Spanakopita, etc.) matching your active city.\n" +
                "• Real-time Pricing: Checkboxes dynamically calculate your total. Click 'Pay Now' to submit your order!"
            );
        }

        // 4. Οδηγίες για Εργαζόμενους 
        private void btnEmployeeHelp_Click(object sender, EventArgs e)
        {
            SetHelpText(
                "⚡ EMPLOYEE AND ROOF MANAGEMENT\n" +
                "• City-Specific Context: Each employee dashboard automatically adapts and filters data based on the active city.\n" +
                "• Roof & Solar Controls: Monitor photovoltaic energy production, battery status, and weather safety to protect the interior.\n" +
                "• View Orders: Click to inspect active cafe orders placed by drivers and passengers.\n" 
            );
        }

        // Βοηθητική μέθοδος για την ενημέρωση του Label
        private void SetHelpText(string text)
        {
            Control[] found = Controls.Find("lblHelpContent", true);
            if (found.Length > 0 && found[0] is Label lbl)
            {
                lbl.Text = text;
            }
        }

        private void btnCloseHelp_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            if (previousForm != null && !previousForm.IsDisposed)
            {
                previousForm.Show();
            }
            this.Close();
        }

        private void HelpForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }
    }
}