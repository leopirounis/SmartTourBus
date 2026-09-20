using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class ClimateControlForm : Form
    {
        private bool isNavigatingBack = false;

        // Μεταβλητή για προσομοίωση εξωτερικών συνθηκών 
        private string weatherCondition = "Hot";

        // Μεταβλητές για την παρακολούθηση της κατάστασης των διακοπτών 
        private bool isCoolingOn = false;
        private bool isHeatingOn = false;
        private bool isEcoModeOn = false;

        public ClimateControlForm()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(ClimateControlForm_FormClosing);

            // Αρχική κατάσταση UI
            lblSystems.Text = "Standby";
            lblEcoFeedback.Text = "";
            btnCooling.Text = "❄️ Cooling: OFF";
            btnHeating.Text = "🔥 Heating: OFF";
            btnEcoMode.Text = "🌱 Eco Mode: OFF";
        }

        // Κουμπί Ψύξης 
        private void btnCooling_Click(object sender, EventArgs e)
        {
            if (!isCoolingOn) // Αν ήταν OFF, το κάνουμε ON
            {
                isCoolingOn = true;
                isHeatingOn = false;
                isEcoModeOn = false;
                weatherCondition = "Hot";

                btnCooling.Text = "❄️ Cooling: ON";
                btnHeating.Text = "🔥 Heating: OFF";
                btnEcoMode.Text = "🌱 Eco Mode: OFF";

                lblSystems.Text = "AC is ON";
                lblEcoFeedback.Text = "Normal energy consumption. Cabin is cooling down.";
                lblEcoFeedback.ForeColor = Color.Blue;
            }
            else // Αν ήταν ON, το κάνουμε OFF
            {
                isCoolingOn = false;
                btnCooling.Text = "❄️ Cooling: OFF";
                lblSystems.Text = "Standby";

                // Εμφάνιση μηνύματος εξοικονόμησης όταν σβήνει η ψύξη
                lblEcoFeedback.Text = "Cooling system disabled. Energy saved: 15 kWh from solar panels!";
                lblEcoFeedback.ForeColor = Color.LightGreen;
            }
        }

        // Κουμπί Θέρμανσης (Toggle On/Off)
        private void btnHeating_Click(object sender, EventArgs e)
        {
            if (!isHeatingOn) // Αν ήταν OFF, το κάνουμε ON
            {
                isHeatingOn = true;
                isCoolingOn = false;
                isEcoModeOn = false;
                weatherCondition = "Cold";

                btnHeating.Text = "🔥 Heating: ON";
                btnCooling.Text = "❄️ Cooling: OFF";
                btnEcoMode.Text = "🌱 Eco Mode: OFF";

                lblSystems.Text = "Heating ON";
                lblEcoFeedback.Text = "Normal energy consumption. Cabin is warming up.";
                lblEcoFeedback.ForeColor = Color.Orange;
            }
            else // Αν ήταν ON, το κάνουμε OFF
            {
                isHeatingOn = false;
                btnHeating.Text = "🔥 Heating: OFF";
                lblSystems.Text = "Standby";

                // Εμφάνιση μηνύματος εξοικονόμησης όταν σβήνει η θέρμανση
                lblEcoFeedback.Text = "Heating reduced/disabled. Energy saved: 12 kWh for the power grid!";
                lblEcoFeedback.ForeColor = Color.LightGreen;
            }
        }

        // Κουμπί Eco (Toggle On/Off)
        private void btnEcoMode_Click(object sender, EventArgs e)
        {
            if (!isEcoModeOn) // Αν ήταν OFF, το κάνουμε ON (σβήνει τα πάντα)
            {
                isEcoModeOn = true;
                isCoolingOn = false;
                isHeatingOn = false;

                btnEcoMode.Text = "🌱 Eco Mode: ON";
                btnCooling.Text = "❄️ Cooling: OFF";
                btnHeating.Text = "🔥 Heating: OFF";

                lblSystems.Text = "Eco ON";

                // Έλεγχος συνθηκών για το σωστό μήνυμα εξοικονόμησης ενέργειας
                if (weatherCondition == "Hot")
                {
                    lblEcoFeedback.Text = "Systems optimized. Energy saved: 15 kWh from solar panels!";
                }
                else
                {
                    lblEcoFeedback.Text = "Systems optimized. Energy saved: 12 kWh for the power grid!";
                }
                lblEcoFeedback.ForeColor = Color.LightGreen;
            }
            else // Αν ήταν ON, το κάνουμε OFF
            {
                isEcoModeOn = false;
                btnEcoMode.Text = "🌱 Eco Mode: OFF";
                lblSystems.Text = "Standby";
                lblEcoFeedback.Text = "Eco Mode disabled. Awaiting climate input.";
                lblEcoFeedback.ForeColor = Color.LightGreen;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            Application.OpenForms["DriverForm"]?.Show();
            this.Close();
        }

        private void ClimateControlForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }

        private void ClimateControlForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
