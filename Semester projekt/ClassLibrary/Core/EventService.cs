using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary.Models;
using ClassLibrary.Repositories;

namespace ClassLibrary.Core
{
    public class EventService
    {
        private IEventRepo _eventRepo;

        public EventService(IEventRepo eventRepo)
        {
            _eventRepo = eventRepo;
        }

        // User story 9: admin opretter en begivenhed, som medlemmerne kan tilmelde sig
        public Event CreateEvent(Member actingMember, string name, string description, DateTime startTime, DateTime endTime)
        {
            if (actingMember == null || !actingMember.IsAdmin)
            {
                throw new ArgumentException("Kun admin må oprette begivenheder.");
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Begivenheden skal have et navn.");
            }
            if (endTime <= startTime)
            {
                throw new ArgumentException("Sluttidspunktet skal være efter starttidspunktet.");
            }

            Event clubEvent = new Event(name, description, startTime, endTime, new List<Member>());
            _eventRepo.Add(clubEvent);
            return clubEvent;
        }

        // User story 9: medlemmerne kan se alle begivenheder
        public List<Event> GetAllEvents()
        {
            return _eventRepo.GetAll();
        }

        // User story 8: et medlem tilmelder sig en begivenhed
        public void SignUp(int eventId, Member member)
        {
            Event clubEvent = _eventRepo.GetById(eventId);
            if (clubEvent == null)
            {
                throw new InvalidOperationException("Begivenheden findes ikke.");
            }
            clubEvent.SignUp(member);
        }
    }
}
