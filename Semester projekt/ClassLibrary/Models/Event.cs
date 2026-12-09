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
            Participants = participants ?? new List<Member>();
        }

        // User story 8: et medlem kan tilmelde sig, men kun én gang
        public void SignUp(Member member)
        {
            foreach (Member participant in Participants)
            {
                if (participant.Id == member.Id)
                {
                    throw new InvalidOperationException("Du er allerede tilmeldt denne begivenhed.");
                }
            }
            Participants.Add(member);
        }

        // User story 9: bruges, når medlemmerne skal se begivenhederne
        public override string ToString()
        {
            return $"{Id}: {Name} ({StartTime:dd-MM-yyyy HH:mm} - {EndTime:HH:mm}), {Participants.Count} tilmeldte. {Description}";
        }
    }
}
