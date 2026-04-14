// ==================== Part 01 - Theory ====================

// Q1:
// Abstraction  => hides HOW something works, shows only WHAT it does (abstract class / interface)
// Encapsulation=> hides DATA, controls access using private fields + properties
// Example: ATM => abstraction: press withdraw, dont know internal logic
//               => encapsulation: PIN stored privately, accessed only through method

// Q2 (4 differences):
// abstract class: can have concrete methods | interface: all abstract by default
// abstract class: can have constructor      | interface: no constructor
// abstract class: one parent only           | interface: can implement many
// abstract class: can have fields/state     | interface: no fields
// use abstract class when classes share code (same family)
// use interface when unrelated classes need same contract

// Q3:
// a) NO, cant do: new Appliance("LG") => abstract class cant be instantiated
// b) PowerConsumption() = abstract  => each appliance has different power, no default makes sense
//    Status()           = virtual   => has default "Standby" but can be changed
//    Label()            = concrete  => same formula for all, no need to override
// c) Toaster.Status() returns "Standby" because Toaster didnt override it, uses parent default

// Q4:
// a) partial class => one class split across multiple files, merged at compile time
//    why: better organization, separate logging from core logic
// b) partial method => signature in one file, impl in another, impl is optional
//    if impl deleted => code still compiles, call is removed by compiler, no error
// c) extension method => adds methods to existing type without modifying it
//    3 rules: 1) static class  2) static method  3) first param has 'this' keyword
// d) output =>  Log: result = 20
//               $20.00

// ==================== Part 02 - Practical ====================

namespace Assignment06
{
    internal interface IPrintable
    {
        void Print();
    }

    internal interface IBookable
    {
        void Book();
        void Cancel();
    }

    // abstract => cant create plain Ticket object, enforced by compiler
    internal abstract class Ticket : IPrintable, IBookable
    {
        private static int total = 0;

        public int TicketId { get; }
        public string MovieName { get; set; }
        public bool IsBooked { get; private set; } = false;

        private decimal price;
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value <= 0) { Console.WriteLine("Price must be > 0"); return; }
                price = value;
            }
        }

        public Ticket(string movieName, decimal price)
        {
            total++;
            TicketId = total;
            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTickets() => total;

        // abstract => every child MUST implement its own version
        public abstract decimal CalculateFinalPrice();

        // virtual => has default, child can override
        public virtual void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        // concrete => same for all ticket types
        public void Book()
        {
            if (IsBooked) { Console.WriteLine($"Ticket #{TicketId} already booked"); return; }
            IsBooked = true;
        }

        public void Cancel()
        {
            if (!IsBooked) { Console.WriteLine($"Ticket #{TicketId} not booked yet"); return; }
            IsBooked = false;
        }
    }

    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seat) : base(movieName, price)
        {
            SeatNumber = seat;
        }

        // Standard => Price * 1.14
        public override decimal CalculateFinalPrice() => Price * 1.14m;

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }
    }

    internal class VIPTicket : Ticket, ICloneable
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50m;

        public VIPTicket(string movieName, decimal price, bool lounge) : base(movieName, price)
        {
            LoungeAccess = lounge;
        }

        // VIP => (Price + ServiceFee) * 1.14  => different calculation
        public override decimal CalculateFinalPrice() => (Price + ServiceFee) * 1.14m;

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {LoungeAccess} | Fee: {ServiceFee} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public object Clone() => new VIPTicket(MovieName, Price, LoungeAccess);
    }

    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, is3D ? price + 30 : price)
        {
            Is3D = is3D;
        }

        // IMAX => Price * 1.14 (price already has +30 if 3D)
        public override decimal CalculateFinalPrice() => Price * 1.14m;

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {Is3D} | Price: {Price} | Final: {CalculateFinalPrice():F2} | Booked: {(IsBooked ? "Yes" : "No")}");
        }
    }

    internal class Projector
    {
        public void Start() => Console.WriteLine("Projector ON");
        public void Stop() => Console.WriteLine("Projector OFF");
    }

    // partial => ticket operations side (Cinema.Reporting.cs has the other side)
    internal partial class Cinema
    {
        public string CinemaName { get; set; }
        private Projector projector;
        protected Ticket[] tickets = new Ticket[20];
        protected int count = 0;

        public Cinema(string name)
        {
            CinemaName = name;
            projector = new Projector();
        }

        public void AddTicket(Ticket t)
        {
            if (count < 20) tickets[count++] = t;
            else Console.WriteLine("Cinema is full");
        }

        public void OpenCinema()
        {
            Console.WriteLine($"=== {CinemaName} Opened ===");
            projector.Start();
        }

        public void CloseCinema()
        {
            projector.Stop();
            Console.WriteLine($"=== {CinemaName} Closed ===");
        }
    }

    // extension methods for Ticket
    // rule 1: static class | rule 2: static method | rule 3: this keyword on first param
    internal static class TicketExtensions
    {
        public static string ToReceipt(this Ticket t)
        {
            return $"========== RECEIPT ==========\n" +
                   $"Movie  : {t.MovieName}\n" +
                   $"Type   : {t.GetType().Name}\n" +
                   $"Price  : {t.Price}\n" +
                   $"Final  : {t.CalculateFinalPrice():F2}\n" +
                   $"Status : {(t.IsBooked ? "Booked" : "Not Booked")}\n" +
                   $"=============================";
        }

        public static decimal TotalRevenue(this Ticket[] arr)
        {
            decimal total = 0;
            for (int i = 0; i < arr.Length; i++)
                total += arr[i].CalculateFinalPrice();
            return total;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("Route Cinema");
            cinema.OpenCinema();

            // a) cant create plain Ticket
            // Ticket t = new Ticket("Test", 100); // ERROR: cannot create instance of abstract class

            // b) create and book all three
            StandardTicket s1 = new StandardTicket("Inception", 80m, "A5");
            VIPTicket v1 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket i1 = new IMAXTicket("Dune", 100m, true);

            s1.Book(); v1.Book(); i1.Book();

            // c) add to cinema and print from Cinema.Reporting
            cinema.AddTicket(s1);
            cinema.AddTicket(v1);
            cinema.AddTicket(i1);
            cinema.PrintAllTickets();

            // d) polymorphism: loop Ticket[], call abstract method on each
            Console.WriteLine("--- Polymorphism: Final Price per Ticket ---");
            Ticket[] all = { s1, v1, i1 };
            for (int i = 0; i < all.Length; i++)
                Console.WriteLine($"{all[i].GetType().Name} => Final Price: {all[i].CalculateFinalPrice():F2}");

            // e) extension method ToReceipt() called naturally on object
            Console.WriteLine("--- Extension Method: Receipt ---");
            Console.WriteLine(v1.ToReceipt());

            // f) extension method TotalRevenue() called naturally on array
            Console.WriteLine("--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {all.TotalRevenue():F2}");

            // g) close cinema
            cinema.CloseCinema();
        }
    }
}