using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace SmartTourBus
{
    public partial class Locations_info : Form
    {
        string selectedCity;

        public Locations_info(string city, int tabIndex)
        {
            InitializeComponent();
            this.selectedCity = city;
            for (int i = 0; i < 4; i++)
                SelectTab(i);

            tabControl1.SelectTab(tabIndex);
        }



        private void SelectTab(int tabIndex)
        {
            tabControl1.SelectedIndex = tabIndex;

            if (tabIndex == 0)
            {
                if (selectedCity == "Athens Tour")
                {
                    tabPage1.Text = "Acropolis";
                    textBox1.Text = "The Acropolis of Athens is an ancient citadel located on a rocky outcrop above the city of Athens, Greece. It contains the remains of several ancient buildings of great architectural and historic significance, the most famous being the Parthenon. " +
                       "The Acropolis is a symbol of classical spirit and civilization, representing the birth of democracy and philosophy.";

                }
                else if (selectedCity == "Berlin Tour")
                {
                    tabPage1.Text = "Brandenburg Gate";
                    textBox1.Text = "The Brandenburg Gate is an 18th-century neoclassical monument in Berlin, Germany. It was commissioned by King Frederick William II of Prussia as a sign of peace and was completed in 1791. The gate has witnessed many historical events, including Napoleon's invasion, the Nazi regime, and the fall of the Berlin Wall. " +
                    "Today, it stands as a symbol of unity and freedom in Germany.";

                }
                else if (selectedCity == "Barcelona Tour")
                {
                    tabPage1.Text = "La Rambla";
                    textBox1.Text = "La Rambla is a vibrant street in the heart of Barcelona, Spain, known for its lively atmosphere, street performers, and historic architecture. " +
                        "It stretches from Plaça de Catalunya to the Christopher Columbus Monument at Port Vell. " +
                        "La Rambla is a popular destination for both locals and tourists, offering a mix of shops, cafes, and cultural experiences.";
                }

            }
            else if (tabIndex == 1)
            {
                if (selectedCity == "Athens Tour")
                {
                    tabPage2.Text = "Temple of Olympian Zeus";
                    textBox2.Text = "The Temple of Olympian Zeus was a massive temple in ancient Athens, dedicated to the king of the Greek gods." +
                        " It was one of the largest temples in the ancient world and a symbol of the power and wealth of Athens during its golden age.";
                }
                else if (selectedCity == "Berlin Tour")
                {
                    tabPage2.Text = "Berlin Television Tower";
                    textBox2.Text = "The Berlin Television Tower (Fernsehturm) is a telecommunications tower in Berlin, Germany." +
                        " It was built in 1969 and served as the tallest structure in Europe until 2005. The tower offers panoramic views of the city from its observation deck.";
                }
                else if (selectedCity == "Barcelona Tour")
                {
                    tabPage2.Text = "Placa de Catalunya";
                    textBox2.Text = "Placa de Catalunya is a large square in central Barcelona, Spain, known for its fountains, statues, and bustling atmosphere. " +
                        "It serves as a major transportation hub and a popular meeting point for locals and tourists alike.";
                }

            }
            else if (tabIndex == 2)
            {
                if (selectedCity == "Athens Tour")
                {
                    tabPage3.Text = "Acropolis Museum";
                    textBox3.Text = "The Acropolis Museum is a modern museum in Athens, Greece, dedicated to the archaeological remains of the ancient Acropolis. " +
                        "It houses a comprehensive collection of artifacts from the site and provides context for understanding the history and significance of the Acropolis.";
                }
                else if (selectedCity == "Berlin Tour")
                {
                    tabPage3.Text = "Museum Island";
                    textBox3.Text = "Museum Island (Museumsinsel) is a UNESCO World Heritage Site in Berlin, Germany, containing five major museums. " +
                        "It is home to the Pergamon Museum, the Altes Museum, the Neues Museum, the Alte Nationalgalerie, and the Bode Museum.";
                }
                else if (selectedCity == "Barcelona Tour")
                {
                    tabPage3.Text = "Casa Batlló";
                    textBox3.Text = "Casa Batlló is a famous modernist building in Barcelona, Spain, designed by Antoni Gaudí. It is known for its unique architecture, colorful facade, and intricate details. " +
                        "The building is a UNESCO World Heritage Site and a symbol of Barcelona's modernist movement.";
                }



            }
            else if (tabIndex == 3)
            {

                if (selectedCity == "Athens Tour")
                {
                    tabPage4.Text = "Ancient Agora of Athens";
                    textBox4.Text = "Ancient Agora of Athens is a historic site in Athens, Greece, that served as the center of ancient Athenian public life. " +
                        "It features the remains of several important buildings and monuments, including the Temple of Hephaestus.";
                }
                else if (selectedCity == "Berlin Tour")
                {
                    tabPage4.Text = "Reichstag Building";
                    textBox4.Text = "The Reichstag Building is the seat of the German Parliament and a symbol of German democracy. " +
                        "It features a distinctive glass dome and is known for its historical significance and architectural beauty.";
                }
                else if (selectedCity == "Barcelona Tour")
                {
                    tabPage4.Text = "Barcelona Cathedral";
                    textBox4.Text = "The Barcelona Cathedral (Catedral de Barcelona) is a large Gothic church in Barcelona, Spain, known for its impressive architecture and historical significance. " +
                        "It features a stunning facade, beautiful interior, and is a UNESCO World Heritage Site.";

                }
            }
        }
    }
}