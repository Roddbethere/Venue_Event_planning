using System;

namespace EventManagementSystem
{
    public class Conference : Event
    {
        public int SpeakerCount { get; set; }

        public Conference(string title, Venue location, decimal budget, int speakers) 
            : base(title, location, budget) // Passing data to the parent (Event)
        {
            SpeakerCount = speakers;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Corporate Conference | Speakers: {SpeakerCount}");
        }
    }
}