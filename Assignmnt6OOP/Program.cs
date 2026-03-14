using System;
using System.Linq;

namespace Assignment06
{
    class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            /*
            Abstraction:
            Abstraction means hiding complex details and showing only the important features.

            Example:
            A car driver only uses the steering wheel and pedals.
            The driver does not see how the engine works.

            Encapsulation:
            Encapsulation means putting data and methods together in one class
            and protecting the data using access modifiers.

            Difference:
            Abstraction -> hides complexity (what the object does).
            Encapsulation -> protects data (how data is stored).

            Real world example:
            ATM Machine:
            - Abstraction: User only sees options (withdraw, deposit).
            - Encapsulation: The bank account balance is protected inside the system.
            */
            #endregion


            #region Q2
            /*
            Difference between Abstract Class and Interface:

            1. Abstract class can have fields and constructors.
               Interface cannot have constructors or fields.

            2. Abstract class can have implemented methods.
               Interface usually contains only method declarations.

            3. A class can inherit only ONE abstract class.
               A class can implement MANY interfaces.

            4. Abstract class can use access modifiers.
               Interface methods are public by default.

            When to use:
            Use Abstract Class:
            when classes share common code.

            Use Interface:
            when different classes must follow the same behavior.
            */
            #endregion


            #region Q3
            /*
            a)
            Appliance a = new Appliance("LG"); ❌ NOT allowed.

            Because Appliance is an abstract class.
            Abstract classes cannot be instantiated.

            b)

            PowerConsumption()
            - abstract method
            - every child class MUST implement it.

            Status()
            - virtual method
            - child class CAN override it if needed.

            Label()
            - concrete method
            - already implemented and used by all classes.

            Designer choice:
            PowerConsumption -> different for every appliance.
            Status -> may change sometimes.
            Label -> same for all appliances.

            c)

            If we call Status() on Toaster:
            it returns "Standby"

            Because Toaster did NOT override the method.
            So it uses the base class version.
            */
            #endregion


            #region Q4
            /*
            a)
            Partial Class:
            A class that is split into multiple files but compiled as one class.

            Reason:
            To organize large code better.

            b)
            Partial Method:
            A method that can be optionally implemented in another file.

            If OnCalculated() implementation is deleted:
            ✔ Code will still compile.

            Because partial methods are optional.

            c)
            Extension Method:
            A method that adds new functionality to an existing class
            without modifying the class.

            Rules:
            1. Must be inside a static class.
            2. Method must be static.
            3. First parameter uses "this".

            d)
            Output:

            result = 20
            Console.WriteLine(result.ToCurrency());

            Output:
            $20.00
            */
            #endregion


            #region Practical Demo

            Console.WriteLine("=== Cinema Opened ===");
            Console.WriteLine("Projector ON\n");

            // Ticket t = new Ticket("Test",100); // ERROR: cannot create abstract class

            Ticket t1 = new StandardTicket("Inception", 80, "A5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Dune", 130, true);

            t1.Book();
            t2.Book();
            t3.Book();

            Cinema cinema = new Cinema();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");

            Ticket[] tickets = { t1, t2, t3 };

            foreach (var t in tickets)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.CalculateFinalPrice()}");
            }

            Console.WriteLine("\n--- Extension Method: Receipt ---");
            Console.WriteLine(t2.GenerateReceipt());

            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {tickets.TotalRevenue()}");

            Console.WriteLine("\nProjector OFF");
            Console.WriteLine("=== Cinema Closed ===");

            #endregion
        }
    }


    #region Ticket Abstract Class

    public abstract class Ticket
    {
        public string Movie { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; set; }

        public Ticket(string movie, double price)
        {
            Movie = movie;
            Price = price;
        }

        public void Book()
        {
            IsBooked = true;
        }

        public virtual void Cancel()
        {
            IsBooked = false;
        }

        public abstract double CalculateFinalPrice();
    }

    #endregion


    #region Ticket Types

    public class StandardTicket : Ticket
    {
        public string Seat { get; set; }

        public StandardTicket(string movie, double price, string seat)
            : base(movie, price)
        {
            Seat = seat;
        }

        public override double CalculateFinalPrice()
        {
            return Price * 1.14;
        }
    }


    public class VIPTicket : Ticket
    {
        public bool Lounge { get; set; }

        public VIPTicket(string movie, double price, bool lounge)
            : base(movie, price)
        {
            Lounge = lounge;
        }

        public override double CalculateFinalPrice()
        {
            return Price + 85;
        }
    }


    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movie, double price, bool is3D)
            : base(movie, price)
        {
            Is3D = is3D;
        }

        public override double CalculateFinalPrice()
        {
            return Price * 1.14;
        }
    }

    #endregion


    #region Cinema Partial Class (Tickets)

    public partial class Cinema
    {
        private System.Collections.Generic.List<Ticket> tickets =
            new System.Collections.Generic.List<Ticket>();

        public void AddTicket(Ticket t)
        {
            tickets.Add(t);
        }
    }

    #endregion


    #region Cinema Partial Class (Reporting)

    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");

            int i = 1;

            foreach (var t in tickets)
            {
                Console.WriteLine($"[Ticket #{i}] {t.Movie} | {t.GetType().Name} | Price: {t.Price} | Final: {t.CalculateFinalPrice()} | Booked: {t.IsBooked}");
                i++;
            }
        }
    }

    #endregion


    #region Extension Methods

    public static class TicketExtensions
    {
        public static string GenerateReceipt(this Ticket t)
        {
            return
$@"========== RECEIPT ==========
Movie  : {t.Movie}
Type   : {t.GetType().Name}
Price  : {t.Price}
Final  : {t.CalculateFinalPrice()}
Status : {(t.IsBooked ? "Booked" : "Not Booked")}
=============================";
        }

        public static double TotalRevenue(this Ticket[] tickets)
        {
            return tickets.Sum(t => t.CalculateFinalPrice());
        }
    }

    #endregion
}