namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        #region Quetion01

        /*
        Q1: Explain how class and struct behave differently

        - Class is a Reference Type (stored in Heap memory).
        - Struct is a Value Type (stored in Stack memory).
        - When assigning a class object, only the reference is copied.
        - When assigning a struct, the actual value is copied.

        Example:
            class A { public int X; }
            struct B { public int X; }

            A a1 = new A();
            A a2 = a1;   // same reference

            B b1 = new B();
            B b2 = b1;   // copied value
        */
        #endregion




        #region Question2
        /*
        Q2: Difference between public and private access modifiers

        - public: member can be accessed from anywhere.
        - private: member can only be accessed inside the same class.
        - private is used for data hiding (Encapsulation).

        Example:
            class Account
            {
                public string Name;
                private double Balance;
            }
        */
        #endregion


 
        #region Question03
        /*
        Q3: Steps to create and use a Class Library in Visual Studio

        1- Create New Project.
        2- Choose Class Library (.NET).
        3- Add classes inside the project.
        4- Build the project.
        5- Right click another project -> Add Reference.
        6- Select the Class Library and use its classes.
        */
        #endregion



        #region Question04
        /*
        Q4: What is a Class Library? Why do we use it?

        A Class Library is a collection of reusable classes compiled
        into a DLL file.

        We use it for:
        - Code reuse
        - Better project organization
        - Easy maintenance
        - Sharing logic between multiple projects
        */

        #endregion



        #region
        // ================= Part02 Supporting Types =================
        enum TicketType
        {
            Standard,
            VIP,
            IMAX
        }

        struct Seat
        {
            public char Row;
            public int Number;

            public Seat(char row, int number)
            {
                Row = row;
                Number = number;
            }

            public override string ToString()
            {
                return $"{Row}{Number}";
            }
        }

        class Ticket
        {
            public string MovieName;
            public TicketType Type;
            public Seat Seat;

            private double Price;

            public Ticket(string movieName, TicketType type, Seat seat, double price)
            {
                Initialize(movieName, type, seat, price);
            }

            public Ticket(string movieName)
            {
                Initialize(movieName, TicketType.Standard, new Seat('A', 1), 50);
            }

            private void Initialize(string movieName, TicketType type, Seat seat, double price)
            {
                MovieName = movieName;
                Type = type;
                Seat = seat;
                Price = price;
            }

            public double CalcTotal(double taxPercent)
            {
                return Price + (Price * taxPercent / 100);
            }

            public void ApplyDiscount(ref double discountAmount)
            {
                if (discountAmount > 0 && discountAmount <= Price)
                {
                    Price -= discountAmount;
                    discountAmount = 0;
                }
            }

            public void PrintTicket(double taxPercent)
            {
                Console.WriteLine($"Movie    : {MovieName}");
                Console.WriteLine($"Type     : {Type}");
                Console.WriteLine($"Seat     : {Seat}");
                Console.WriteLine($"Price    : {Price:F2}");
                Console.WriteLine($"Total ({taxPercent}% tax) : {CalcTotal(taxPercent):F2}");
            }
        }

        // ================= Program =================

        internal class Pr0
        {
            static void Main(string[] args)
            {
                Console.WriteLine("===== Movie Ticket Booking System =====\n");

                Console.Write("Enter Movie Name: ");
                string movie = Console.ReadLine() ?? "";

                Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine() ?? "0");

                Console.Write("Enter Seat Row (A, B, C...): ");
                char row = (Console.ReadLine() ?? "A")[0];

                Console.Write("Enter Seat Number: ");
                int number = int.Parse(Console.ReadLine() ?? "1");

                Console.Write("Enter Price: ");
                double price = double.Parse(Console.ReadLine() ?? "0");

                Console.Write("Enter Discount Amount: ");
                double discount = double.Parse(Console.ReadLine() ?? "0");

                Seat seat = new Seat(row, number);
                Ticket ticket = new Ticket(movie, type, seat, price);

                Console.WriteLine("\n===== Ticket Info =====");
                ticket.PrintTicket(14);

                Console.WriteLine("\n===== After Discount =====");
                Console.WriteLine($"Discount Before : {discount:F2}");

                ticket.ApplyDiscount(ref discount);

                Console.WriteLine($"Discount After  : {discount:F2}");
                ticket.PrintTicket(14);
                #endregion
            }
        }
    }

}