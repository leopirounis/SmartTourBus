using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class AlertForm : Form
    {
        public AlertForm(int scenario)
        {
            InitializeComponent();

            // Ρυθμίσεις εμφάνισης παραθύρου (να μοιάζει με popup)
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ControlBox = false; // Κρύβει το X πάνω δεξιά για να πατάνε υποχρεωτικά το OK
            this.Text = "Dash Report";

            // Επιλογή μηνυμάτων και χρωμάτων ανάλογα με το τυχαίο σενάριο
            switch (scenario)
            {
                case 1:
                    lblLine1.Text = "✅ Speed and Lane: Within limits.";
                    lblLine1.ForeColor = Color.LightGreen;

                    lblLine2.Text = "☕ Warning: Fatigue detected. Consider ordering a coffee!";
                    lblLine2.ForeColor = Color.DarkOrange;

                    lblLine3.Text = "🛑 Safety: Passengers are still alighting, please do not close the doors.";
                    lblLine3.ForeColor = Color.Red;
                    break;

                case 2:
                    lblLine1.Text = "✅ Speed: 40 km/h (Optimal).";
                    lblLine1.ForeColor = Color.LightGreen;

                    lblLine2.Text = "✅ Lane assist: Active and stable.";
                    lblLine2.ForeColor = Color.LightGreen;

                    lblLine3.Text = "✅ Safety: All doors secured. Ready to depart.";
                    lblLine3.ForeColor = Color.LightGreen;
                    break;

                case 3:
                    lblLine1.Text = "⚠️ Warning: Speed limit exceeded! Please slow down.";
                    lblLine1.ForeColor = Color.Red;

                    lblLine2.Text = "✅ Driver state: Alert.";
                    lblLine2.ForeColor = Color.LightGreen;

                    lblLine3.Text = "✅ Safety: Doors are safely closed.";
                    lblLine3.ForeColor = Color.LightGreen;
                    break;

                case 4:
                    lblLine1.Text = "⚠️ Warning: Lane departure detected!";
                    lblLine1.ForeColor = Color.Red;

                    lblLine2.Text = "☕ System suggestion: Fatigue detected. Consider a coffee.";
                    lblLine2.ForeColor = Color.DarkOrange;

                    lblLine3.Text = "✅ Safety: Passengers safely seated.";
                    lblLine3.ForeColor = Color.LightGreen;
                    break;
            }
        }

        private void btnOk_Click_1(object sender, EventArgs e)
        {
            // Κλείνει το αναδυόμενο παράθυρο
            this.Close();
        }
    }
}