using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public Member Member { get; set; }
        public Boat Boat { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Destination { get; set; }
        public bool IsReturned { get; set; }

        public Booking(int id, Member member, Boat boat, DateTime startTime, DateTime endTime, string destination, bool isReturned)
        {
            Id = id;
            Member = member;
            Boat = boat;
            StartTime = startTime;
            EndTime = endTime;
            Destination = destination;
            IsReturned = isReturned;
        }
    }
}
