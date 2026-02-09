using System;

namespace ConsoleApp9
{
    class Program
    {
        enum DayOfWeek
        {
            saturday, sunday, monday, tuesday, wednesday, thursday, friday
        }
        static void Main(string[] args)
        {
            Console.Write("enter a day number from (0-6):");
            int daynumber = int.Parse(Console.ReadLine());

            if (daynumber < 0 || daynumber > 6)
            {
                Console.WriteLine("wrong number");
                return;
            }

            DayOfWeek day = (DayOfWeek)daynumber;
            Console.WriteLine($"Day: {day}");

            switch (day)
            {
                case DayOfWeek.saturday:
                case DayOfWeek.sunday:
                case DayOfWeek.friday:
                    Console.WriteLine("It's holiday");
                    break;

                default:
                    Console.WriteLine("It's work");
                    break;
            }
        }
    }
}
