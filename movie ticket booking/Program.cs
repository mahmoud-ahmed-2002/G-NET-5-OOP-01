using movie_ticket_booking.Enums;

namespace movie_ticket_booking
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            bool isparsed = false;

            Console.WriteLine("            Welcome to the Movie Ticket Booking System!");
            Console.WriteLine("            -------------------------------------------");

            Console.Write("Please enter the name of the movie you want to watch: ");
            string movieName = Console.ReadLine();
            TypeTicket typeTicket;
            do
            {
                Console.Write("Enter the type of ticket (Standard = 0 , VIP = 1 , IMaX = 2): ");
            } while (!Enum.TryParse<TypeTicket>(Console.ReadLine(), out typeTicket) || !Enum.IsDefined(typeof(TypeTicket), typeTicket));
            Console.Write("Enter seat row (A , B , c ,......) : ");
            char seatrow = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();
            int seatNumber;
            do
            {
                Console.Write("Enter seat number : ");
                isparsed = int.TryParse(Console.ReadLine(), out seatNumber);
            } while (!isparsed || seatNumber <= 0);
            string seat = $"{seatrow}{seatNumber}";
            int price;
            do
            {
                Console.Write("Enter price :");
                isparsed = int.TryParse(Console.ReadLine(), out price);
            } while (!isparsed);
            int discount;
            do
            {
                Console.Write("Enter Discount Amount :");
                isparsed = int.TryParse(Console.ReadLine(), out discount);
            } while (!isparsed);


            Ticket ticket1 = new Ticket(movieName);
            Ticket ticket2= new Ticket(movieName,typeTicket,seat,price);
            ticket1.TicketInfo();
            ticket2.TicketInfo();
            //Console.WriteLine(typeTicket.ToString());


        }
    }
}