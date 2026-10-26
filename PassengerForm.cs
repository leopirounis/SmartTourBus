using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SmartTourBus
{
   
    
    
    
    public partial class PassengerForm : Form

    {
        private string selectedTour;
        class Seat
        {
            public string Id;
            public Rectangle Bounds;
            public bool Taken;

            public Seat(string id, Rectangle bounds, bool taken)
            {
                Id = id;
                Bounds = bounds;
                Taken = taken;
            }

            public static List <Seat> BuildSeats()
            {

                var list = new List<Seat>();
                //Επιλογή θέσης 
                string[] rows = { "A", "B", "C", "D" };
                int[] xPositions ={207,318,424};




                for (int seatNo = 1; seatNo <= 3; seatNo++)
                {
                    bool taken = false;
                    int x = xPositions[seatNo - 1];
                    //Πάνω σειρά 
                    list.Add(new Seat($"{seatNo}A", new Rectangle(x, 89, 42, 42),taken));
                    list.Add(new Seat($"{seatNo}B", new Rectangle(x + 49, 89, 42, 42),taken));
                    list.Add(new Seat($"{seatNo}C", new Rectangle(x, 139, 42, 42),taken));
                    list.Add(new Seat($"{seatNo}D", new Rectangle(x + 49, 139, 42, 42), taken));
                   

                }

                for (int seatNo = 4; seatNo <= 6; seatNo++)
                {
                    bool taken; 
                    // Κάτω σειρά
                    if (seatNo == 5)
                    {
                       taken = true;
                    }
                    else { taken= false; }
              
                    int x = xPositions[seatNo - 4];
               
                    list.Add(new Seat($"{seatNo}A", new Rectangle(x, 255, 42, 42), taken));
                    list.Add(new Seat($"{seatNo}B", new Rectangle(x + 49, 255, 42, 42), taken));
                    list.Add(new Seat($"{seatNo}C", new Rectangle(x, 309, 42, 42), taken));
                    list.Add(new Seat($"{seatNo}D", new Rectangle(x + 49, 309, 42, 42), taken));
                    
                }


               // Ζώνη 2 
                list.Add(new Seat("7A", new Rectangle(545, 101, 42, 42),false));
                list.Add(new Seat("7B", new Rectangle(598, 101, 42, 42),false));
                list.Add(new Seat("7C", new Rectangle(655, 101, 42, 42), false));
                list.Add(new Seat("7D", new Rectangle(708, 101, 42, 42), false));

                list.Add(new Seat("8A", new Rectangle(545, 292, 42, 42),false));
                list.Add(new Seat("8B", new Rectangle(598, 292, 42, 42), false));
                list.Add(new Seat("8C", new Rectangle(655, 292, 42, 42), false));
                list.Add(new Seat("8D", new Rectangle(708, 292, 42, 42), true));

                list.Add(new Seat("7E", new Rectangle(763,101,42,42), false));
                list.Add(new Seat("8E", new Rectangle(818,101,42,42), false));
                list.Add(new Seat("8E", new Rectangle(763, 292, 42, 42), false));
                list.Add(new Seat("8F", new Rectangle(818, 292, 42, 42), false));

                

                return list;
            }
        }
       

        Seat selectedSeat = null;


        private bool isNavigatingBack = false;
        public PassengerForm(string selectedTour)
        {
            InitializeComponent();
            this.selectedTour = selectedTour;
           

        }

        private void PassengerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
          
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            Application.OpenForms["MainMenuForm"]?.Show();
            this.Close();
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            var seat = seats.FirstOrDefault(s => s.Bounds.Contains(e.Location));
            if (seat == null) return;

            if (seat.Taken)
                MessageBox.Show("Sorry, this seat is occupied.");
            else
            {
                selectedSeat = seat;
                pictureBox1.Invalidate();
            }
        }

           readonly List<Seat> seats = Seat.BuildSeats();

            private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (selectedSeat == null) return;

            using var fill = new SolidBrush(Color.FromArgb(90, Color.LimeGreen));
            using var pen = new Pen(Color.LimeGreen, 3);
            e.Graphics.FillRectangle(fill, selectedSeat.Bounds);
            e.Graphics.DrawRectangle(pen, selectedSeat.Bounds);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedSeat == null)
                MessageBox.Show("Please select a valid seat.");
            else {
                using (var frm = new TicketForm(selectedTour,selectedSeat.Id))
                {
                    frm.ShowDialog();
                }
                //Passenger_Menu mypassenger = new Passenger_Menu(selectedTour);
                //mypassenger.Show();

                isNavigatingBack = true;
                this.Close();
            }

           


        }
    }
    }
