using movie_ticket_booking.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace movie_ticket_booking
{
    internal class Ticket
    {
        string movieName;
        TypeTicket type;
        string set;
        private double price;

        public Ticket(string movieName, TypeTicket type, string set, double price)
        {
            this.movieName = movieName;
            this.type = type;
            this.set = set;
            this.price = price;
        }

        public Ticket (string movieName) :this(movieName,TypeTicket.Standard ,"A1",50)
        {
           
        }
        public double CalcTotal(double price)
        {
            double tax = price * .14;
            
            return price+tax;
        }

        public void TicketInfo()
        {
            Console.WriteLine("========== Ticket Info ==========");
            Console.WriteLine($"Movie       : {movieName}");
            Console.WriteLine($"Type        : {type.ToString()}");
            Console.WriteLine($"Seat        : {set}");
            Console.WriteLine($"Price       : {price}");
            Console.WriteLine($"Total (14%) : {CalcTotal(price)}");
        }

    }
}
