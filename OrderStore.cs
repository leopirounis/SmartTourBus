using System.Collections.Generic;
using System.Linq;

namespace SmartTourBus
{
    public static class OrderStore
    {
        public static List<string> Orders = new List<string>();

        // Μέθοδος που φιλτράρει τις παραγγελίες ανά πόλη
        public static List<string> GetOrdersByCity(string city)
        {
            return Orders.Where(o => o.Contains($"City: {city}")).ToList();
        }
    }
}