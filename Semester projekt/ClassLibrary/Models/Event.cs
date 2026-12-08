using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Admin CreatedBy { get; set; }
        public List<Member> Participants { get; set; }

        public Event(int id, string name, string description, DateTime startTime, DateTime endTime, Admin createdBy, List<Member> participants)
        {
            Id = id;
            Name = name;
            Description = description;
            StartTime = startTime;
            EndTime = endTime;
            CreatedBy = createdBy;
            Participants = participants;
        }
        public void SignUp(Member member)
        {
            Participants.Add(member);
        }
    }
}
