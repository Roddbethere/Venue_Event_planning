using System;

namespace EventManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Venue techCenter = new Venue("Grand Plaza Tech Center", 500);

            Conference annualSummit = new Conference(
                "Global Tech Summit 2026", 
                techCenter, 
                25000.00m, 
                12
            );

            Console.WriteLine("--- Event Management System Output ---");
            annualSummit.DisplayInfo();
        }
    }
}