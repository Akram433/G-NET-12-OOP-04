using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class Ticket
    {

        private static int _nextId = 1;

        public int TicketId { get; private set; }
        public string MovieName { get; set; }
        public decimal Price { get; protected set; }

        private const decimal TaxRate = 0.14m;
        public decimal PriceAfterTax => Math.Round(Price * (1 + TaxRate), 2);

        public Ticket(string movieName, decimal price)
        {
            TicketId = _nextId++;
            MovieName = movieName;
            Price = price;
        }

        public void SetPrice(decimal price)
        {
            Console.WriteLine($"Setting price directly: {price}");
            Price = price;
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            decimal result = basePrice * multiplier;
            Console.WriteLine($"Setting price with multiplier: {basePrice} x {multiplier} = {result}");
            Price = result;
        }

        public virtual void PrintTicket()
        {
            Console.WriteLine(
                $"Ticket #{TicketId} | {MovieName} | "
                + $"Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }

    }
}
