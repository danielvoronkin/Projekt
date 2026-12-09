using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class Booking
    {
        private static int _nextId = 1;
        public int Id { get;private set; }
        public Member Member { get; set; }
        public Boat Boat { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Destination { get; set; }
        public bool IsReturned { get; set; }

        public Booking(Member member, Boat boat, DateTime startTime, DateTime endTime, string destination, bool isReturned)
        {
            Id = _nextId++;
            Member = member;
            Boat = boat;
            StartTime = startTime;
            EndTime = endTime;
            Destination = destination;
            IsReturned = false;
        }

        // User story 3: er båden ikke kommet tilbage til tiden?
        public bool IsOverdue(DateTime currentTime)
        {
            return !IsReturned && currentTime > EndTime;
        }

        // User story 3: viser, hvem der bruger båden, og i hvilket tidsrum
        public override string ToString()
        {
            return $"{Member.Name} har {Boat.Name} fra {StartTime:dd-MM HH:mm} til {EndTime:dd-MM HH:mm} ({Destination})";
        }
    }
}
