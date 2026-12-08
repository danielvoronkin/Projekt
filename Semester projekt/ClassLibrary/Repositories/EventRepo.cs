using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public class EventRepo : IEventRepo
    {
        public List<Event> Events = new();
        public void Add(Event clubEvent)
        {
            if (Events.Contains(clubEvent))
            {
                throw new ArgumentException("Begivenheden findes allerede");
            }
            else
            {
                Events.Add(clubEvent);
            }
        }

        public void Delete(int id)
        {
            Event clubEvent = GetById(id);
            if (clubEvent != null)
            {
                Events.Remove(clubEvent);
            }
            else
            {
                throw new InvalidOperationException("Begivenheden findes ikke");
            }
        }

        public List<Event> GetAll()
        {
            return Events.ToList();
        }

        public Event GetById(int id)
        {
            foreach(Event clubEvent in Events)
            {
                if (clubEvent.Id == id)
                {
                    return clubEvent;
                }
            }
            return null;
        }

        public void Update(Event clubEvent)
        {
            Event oldEvent = GetById(clubEvent.Id);

            if (oldEvent != null);
            {
                Events.Remove(oldEvent);
                Events.Add(clubEvent);
            }
        }
    }
}
