using System;

namespace EventManagementSystem
{
    public class Venue
    {
        public string Name { get; set; }
        public int Capacity { get; set; }

        public Venue(string name, int capacity)
        {
            Name = name;
            Capacity = capacity;
        }
    }
}