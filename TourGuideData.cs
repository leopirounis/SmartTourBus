using System;
using System.Collections.Generic;
using System.Text;

namespace SmartTourBus
{
    //Περιοχές επίσκεψης για κάθε πόλη, με βάση τις συντεταγμένες των εικόνων
    public class TourGuideData
    {
        private const float MetresPerPx = 3f;   // Αντιστοιχία1 map pixel = 3 m
        private const int MaxShown = 5;         // Max rows in the Cultural Sites list
        private const int DineRows = 2;         // Πόσες αφορούν το Wine & Dine (όταν έχει επιλεγεί)
        private const int Always = 5000;        // reach for places that should always be listed

        
        private class Place
        {
            public string Name;
            public float X, Y;
            public int Reach;
            public int Dist;    // metres from the dot, set on every refresh

            public Place(string name, float x, float y, int reach)
            {
                Name = name; X = x; Y = y; Reach = reach;
            }
        }

        // ---- data για κάθε πόλη ----

        private static Dictionary<string, Place[]> siteData = new Dictionary<string, Place[]>
        {
            ["Athens Tour"] = new Place[]
            {
                new Place("Parthenon",                      290,  240, 1800),
                new Place("Acropolis Museum",               330,  410, 1500),
                new Place("Ancient Agora",                  535,  285, 1000),
                new Place("Plaka",                          432,  428, 1000),
                new Place("Monastiraki",                    496,  356,  900),
                new Place("Syntagma & Parliament",          620,  398,  600),
                new Place("National Garden",                705,  492, 1000),
                new Place("Temple of Olympian Zeus",        672,  610, 1500),
                new Place("Panathenaic Stadium",           1030,  500, 1200),
                new Place("Filopappou Hill",                120,  560, 1500),
                new Place("Lycabettus Hill",                800,    8, 1200),
                new Place("National Archaeological Museum", 470, -190, 1600),
                new Place("SNFCC",                          250,  830, 2500),
            },
            ["Berlin Tour"] = new Place[]
            {
                new Place("Brandenburg Gate",    400, 413, Always),
                new Place("Reichstag",           250, 265, Always),
                new Place("Museum Island",       660, 268, Always),
                new Place("TV Tower",            980, 490, Always),
                new Place("Victory Column",      206, 570, Always),
                new Place("Berlin Wall",        1110, 186, Always),
                new Place("Checkpoint Charlie",  640, 700, Always),
            },
            ["Barcelona Tour"] = new Place[]
            {
                new Place("Sagrada Família",     960, 395, Always),
                new Place("Barcelona Cathedral", 735, 505, Always),
                new Place("La Rambla",           700, 555, Always),
                new Place("Columbus Monument",   796, 712, Always),
                new Place("Arc de Triomf",       770, 172, Always),
            },
        };

        // Εστιατόρια (shown when "Include Wine & Dine" is ticked)
        private static Dictionary<string, Place[]> restaurantData = new Dictionary<string, Place[]>
        {
            ["Athens Tour"] = new Place[]
            {
                new Place("Ouzeri Kalliope",   420, 440, 900),
                new Place("Athens Cafe",    400, 470, 900),
                new Place("Rooftop Elia",      520, 345, 900),
                new Place("Meze Thalassa",     600, 440, 900),
                new Place("Wine Bar Oinos",    650, 340, 900),
                new Place("Kafeneio Platanos", 740, 560, 900),
                new Place("Cafe Panathina",    960, 520, 900),
            },
            ["Berlin Tour"] = new Place[]
            {
                new Place("Brauhaus Spree",    470, 440, 900),
                new Place("Berlin Cafe",        560, 450, 900),
                new Place("Weinstube Mitte",   330, 450, 900),
                new Place("Currywurst Eck",    800, 470, 900),
                new Place("Bierhalle Alex",    940, 430, 900),
                new Place("Baeckerei Hafer",   650, 560, 900),
            },
            ["Barcelona Tour"] = new Place[]
            {
                new Place("Tapas Cala",         650, 470, 900),
                new Place("Cerveceria Sol",     690, 430, 900),
                new Place("Bodega Marina",      780, 640, 900),
                new Place("Vermut del Born",    560, 520, 900),
                new Place("Xocolateria Dolca",  880, 380, 900),
                new Place("Pastisseria Aurora", 860, 270, 900),
            },
        };

        // fictional bus stops for the "Find a Bus Stop" dropdown
        private static Dictionary<string, Place[]> stopData = new Dictionary<string, Place[]>
        {
            ["Athens Tour"] = new Place[]
            {
                new Place("Syntagma Stop",         610, 420, Always),
                new Place("Monastiraki Stop",      480, 370, Always),
                new Place("Acropolis Museum Stop", 360, 420, Always),
                new Place("Zappeion Stop",         760, 570, Always),
                new Place("Stadium Stop",         1000, 520, Always),
            },
            ["Berlin Tour"] = new Place[]
            {
                new Place("Brandenburger Tor Stop", 420, 425, Always),
                new Place("Museumsinsel Stop",      600, 420, Always),
                new Place("Tiergarten Stop",        300, 500, Always),
                new Place("Alexanderplatz Stop",    900, 470, Always),
                new Place("Friedrichstrasse Stop",  640, 640, Always),
            },
            ["Barcelona Tour"] = new Place[]
            {
                new Place("Placa Catalunya Stop",  606, 405, Always),
                new Place("Cathedral Stop",        730, 520, Always),
                new Place("Sagrada Familia Stop",  930, 440, Always),
                new Place("Arc de Triomf Stop",    760, 200, Always),
                new Place("Port Vell Stop",        780, 690, Always),
            },
        };

        // ---- the chosen city's places ----

        private Place[] sites, restaurants, stops;

        public TourGuideData(string tourCity)
        {
            sites = siteData[tourCity];
            restaurants = restaurantData[tourCity];
            stops = stopData[tourCity];
        }

        // ---- what the form calls ----

        // Cultural Sites rows, nearest first. With Wine & Dine ticked, some rows are restaurants.
        public string[] Sites(PointF dot, bool withDining)
        {
            List<Place> places;
            if (withDining)
            {
                places = Nearest(sites, dot, MaxShown - DineRows);
                places.AddRange(Nearest(restaurants, dot, DineRows));
                places.Sort((a, b) => a.Dist.CompareTo(b.Dist));
            }
            else
            {
                places = Nearest(sites, dot, MaxShown);
            }

            var rows = new List<string>();
            foreach (Place p in places)
            {
                string name = Array.IndexOf(restaurants, p) >= 0 ? "Dine: " + p.Name : p.Name;
                rows.Add(name + " - " + Fmt(p.Dist));
            }
            return rows.ToArray();
        }

        // Nearby Stops rows, nearest first.
        public string[] Stops(PointF dot)
        {
            var rows = new List<string>();
            foreach (Place p in Nearest(stops, dot, 5))
                rows.Add(p.Name + " - " + Fmt(p.Dist));
            return rows.ToArray();
        }

        // "Syntagma Stop - 240 m"  ->  "Syntagma Stop"
        public static string NameOf(string row)
        {
            return row.Substring(0, row.IndexOf(" - "));
        }

        // ---- helpers ----

        // The nearest places that are within their own reach (at most 'take'), nearest first.
        private List<Place> Nearest(Place[] places, PointF dot, int take)
        {
            var found = new List<Place>();
            foreach (Place p in places)
            {
                double dx = p.X - dot.X;
                double dy = p.Y - dot.Y;
                double metres = Math.Sqrt(dx * dx + dy * dy) * MetresPerPx;
                p.Dist = (int)(Math.Round(metres / 10) * 10);   // round to 10 m
                if (p.Dist <= p.Reach) found.Add(p);
            }
            found.Sort((a, b) => a.Dist.CompareTo(b.Dist));
            if (found.Count > take) found.RemoveRange(take, found.Count - take);
            return found;
        }

        private static string Fmt(int metres)
        {
            if (metres < 1000) return metres + " m";
            return (metres / 1000f).ToString("0.0") + " km";
        }

    }
}
