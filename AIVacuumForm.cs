using System;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class AIVacuumForm : Form
    {
        private bool isNavigatingBack = false;
        private System.Windows.Forms.Timer vacuumTimer;
        private int progress = 0;

        public AIVacuumForm()
        {
            InitializeComponent();
            // Αυτό λέει στο πρόγραμμα: "Όταν πατηθεί το X, τρέξε τη μέθοδο AIVacuumForm_FormClosing"
            this.FormClosing += new FormClosingEventHandler(AIVacuumForm_FormClosing);

            // --- ΝΕΟΣ ΚΩΔΙΚΑΣ: Εικόνα φόντου κατά την εκκίνηση ---
            // (Άλλαξε το 'vacuum_init' με το πραγματικό όνομα της εικόνας σου στα Resources)
            this.BackgroundImage = Properties.Resources.vacuum_inistialising;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Αρχικοποίηση των Labels 
            lblStatus.Text = "Initializing AI Vacuum...";
            lblResult.Text = "";
            progressBarVacuum.Value = 0;

            // Ρύθμιση του χρονομέτρου (Timer) για την προσομοίωση φόρτωσης
            vacuumTimer = new System.Windows.Forms.Timer(); ;
            vacuumTimer.Interval = 3000; // 3000 χιλιοστά του δευτερολέπτου (3 δευτερόλεπτα) ανά βήμα
            vacuumTimer.Tick += VacuumTimer_Tick;
            vacuumTimer.Start(); // Ξεκινάει αυτόματα με το που ανοίγει η φόρμα
        }

        private void VacuumTimer_Tick(object sender, EventArgs e)
        {
            progress += 20; // Αυξάνει την μπάρα κατά 20%

            if (progress <= 100)
            {
                progressBarVacuum.Value = progress;
            }

            // Αλλαγή μηνυμάτων ανάλογα με την πρόοδο (βάσει εκφώνησης)
            if (progress == 20)
            {
                lblStatus.Text = "Status: Deploying robotic legs...";
            }
            else if (progress == 40)
            {
                lblStatus.Text = "Status: Navigating through passenger seats...";
            }
            else if (progress == 60)
            {
                lblStatus.Text = "Status: Cleaning floors and scanning debris...";
            }
            else if (progress == 80)
            {
                lblStatus.Text = "Status: Analyzing objects using AI...";
            }
            else if (progress >= 100)
            {
                vacuumTimer.Stop(); // Σταματάμε το χρονόμετρο
                lblStatus.Text = "Status: Cleaning Complete. Retracting legs.";
                ShowRandomResult(); // Καλούμε τη μέθοδο για το τυχαίο αποτέλεσμα
            }
        }

        private void ShowRandomResult()
        {
            Random rnd = new Random();
            int scenario = rnd.Next(1, 5); // Παράγει τυχαίο αριθμό 1 έως 4

            // Εμφάνιση τυχαίου αποτελέσματος και αλλαγή εικόνας φόντου
            switch (scenario)
            {
                case 1:
                    lblResult.Text = "RESULT:\n✅ Bus is clean. No valuable items found.";
                    lblResult.ForeColor = System.Drawing.Color.Green;
                    // Εικόνα όταν δεν βρήκε τίποτα
                    this.BackgroundImage = Properties.Resources.deploying_leg;
                    break;
                case 2:
                    lblResult.Text = "RESULT:\n⚠️ VALUABLE FOUND: [Passport].\nSystem notified the driver and company.";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    // Εικόνα όταν βρήκε αντικείμενο
                    this.BackgroundImage = Properties.Resources.item_found;
                    break;
                case 3:
                    lblResult.Text = "RESULT:\n⚠️ VALUABLE FOUND: [Jewelry / Watch].\nItem secured. Alerts sent.";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    // Εικόνα όταν βρήκε αντικείμενο
                    this.BackgroundImage = Properties.Resources.item_found;
                    break;
                case 4:
                    lblResult.Text = "RESULT:\n⚠️ VALUABLE FOUND: [Wallet / Money].\nItem secured. Alerts sent.";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    // Εικόνα όταν βρήκε αντικείμενο
                    this.BackgroundImage = Properties.Resources.item_found;
                    break;
            }
        }


        private void AIVacuumForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Αν ΔΕΝ πατήσαμε το Back (δηλαδή πατήσαμε το κόκκινο X)
            if (!isNavigatingBack)
            {
                // Κλείνει εντελώς όλη η εφαρμογή
                Application.Exit();
            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            // Ενημερώνουμε το σύστημα ότι πάμε πίσω
            isNavigatingBack = true;

            // Εμφανίζουμε το ταμπλό του οδηγού
            Application.OpenForms["DriverForm"]?.Show();

            // Κλείνουμε τη φόρμα της σκούπας
            this.Close();
        }

        private void title_Click(object sender, EventArgs e)
        {

        }

        private void AIVacuumForm_Load(object sender, EventArgs e)
        {

        }
    }
}