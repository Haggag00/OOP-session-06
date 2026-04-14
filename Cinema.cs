using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_session_06
{
    internal partial class Cinema
    {
        // print all tickets => from the reporting side of the partial class
        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");
            for (int i = 0; i < count; i++)
                tickets[i].Print();
        }

        public void ShowStats()
        {
            Console.WriteLine($"Total tickets: {count}");
        }
    }
}
