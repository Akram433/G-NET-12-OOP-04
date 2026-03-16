using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class Cinema
    {
        private Ticket[] _tickets;
        private int _count = 0;

        public Cinema(int capacity = 10) { _tickets = new Ticket[capacity]; }

        public void Open()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            Console.WriteLine("Projector started.");
        }

        public void Close()
        {
            Console.WriteLine("========== Cinema Closed ==========");
            Console.WriteLine("Projector stopped.");
        }

        public void AddTicket(Ticket t)
        {
            if (_count < _tickets.Length) _tickets[_count++] = t;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("========== All Tickets ==========");
            for (int i = 0; i < _count; i++)
                _tickets[i].PrintTicket();
        }

        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("========== Process Single Ticket ==========");
            t.PrintTicket();
        }


    }
}
