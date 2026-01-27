using System;

namespace EventManagementSystem
{
    public class Event
    {
        public string Title { get; set; }
        public Venue Location { get; set; } // Class interaction
        public decimal BaseBudget { get; set; }

        public Event(string title, Venue location, decimal budget)
        {
            Title = title;
            Location = location;
            BaseBudget = budget;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Event: {Title} at {Location.Name}");
        }
    }
}