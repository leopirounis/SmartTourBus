using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;


namespace SmartTourBus
{
    public partial class TourGuide : Form
    {
        private bool isNavigatingBack = false;
        private string tourCity;
        private readonly List<PointF> trail = new List<PointF>();
        private PointF dot = new PointF(600, 400);   // starts on the plaza
        private float dy = -3f;

       
        private bool moveHoriz = true;       // alternates: horizontal stretch, then vertical stretch
        private float travelled = 0;         // distance covered in the current stretch
        private float vdir = -1;             // -1 = up, +1 = down
        private const float Speed = 2f;      // pixels per tick
        private const float StepLen = 60f;
        private float hdir = 1f;
        
        private static float endX = 1000;
        private float startX = 1200 - endX;




        public TourGuide(string tourCity)
        {
            InitializeComponent();
            this.tourCity = tourCity;
            if (tourCity == "Athens Tour")
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox1.Image = Properties.Resources.city_athens;

            }
            else if (tourCity == "Berlin Tour")
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox1.Image = Properties.Resources.city_berlin;
            }
            else if (tourCity == "Barcelona Tour")
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
                pictureBox1.Image = Properties.Resources.city_barcelona;
            }
            
            timer1.Start();
        }


        private void btnBack_Click(object sender, EventArgs e)
        {

            ///

        }
        private void TourGuide_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isNavigatingBack)
            {
                Application.Exit();
            }
        }


        private void btBack_Click_2(object sender, EventArgs e)
        {
            isNavigatingBack = true;
            Passenger_Menu passengerMenu = new Passenger_Menu(tourCity);
            passengerMenu.Show();
            this.Close();
        }


        


        private void timer1_Tick(object sender, EventArgs e)
        {
            if (moveHoriz) dot.X += Speed*hdir;
            else dot.Y += Speed * vdir;
            travelled += Speed;

            if (travelled >= StepLen)
            {
                travelled = 0;
                // after a vertical stretch, turn around if we've reached the top or bottom
                if (!moveHoriz && (dot.Y <= 250 || dot.Y >= 550)) vdir = -vdir;
                if (moveHoriz && (dot.X >= endX || dot.X <= startX)) hdir = -hdir;
                moveHoriz = !moveHoriz;


            }

            

            trail.Add(dot);
            pictureBox1.Invalidate();
        }


        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (trail.Count > 1)
                using (var pen = new Pen(Color.FromArgb(170, 52, 120, 246), 3) { DashStyle = DashStyle.Dash })
                    g.DrawLines(pen, trail.ToArray());

            using (var halo = new SolidBrush(Color.FromArgb(60, 52, 120, 246)))
                g.FillEllipse(halo, dot.X - 16, dot.Y - 16, 32, 32);
            g.FillEllipse(Brushes.White, dot.X - 9, dot.Y - 9, 18, 18);
            using (var core = new SolidBrush(Color.FromArgb(52, 120, 246)))
                g.FillEllipse(core, dot.X - 6.5f, dot.Y - 6.5f, 13, 13);



        }

       
    }
}
