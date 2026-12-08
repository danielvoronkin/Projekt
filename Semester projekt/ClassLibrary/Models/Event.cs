using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class Event
    {
        private static int _nextId = 1;
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<Member> Participants { get; set; }

        public Event( string name, string description, DateTime startTime, DateTime endTime, List<Member> participants)
        {
            Id = _nextId++;
            Name = name;
            Description = description;
            StartTime = startTime;
            EndTime = endTime;
            Participants = participants;
        }
        public void SignUp(Member member)
        {
            Participants.Add(member);
        }
    }
}
