using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public class EventRepo : IEventRepo
    {
        public List<Event> Events = new();
        internal void Add(Event clubEvent)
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
            if (Events.Cointains(id))
            {
                Events.Remove(id)
            }
            else
            {
                throw new InvalidOperationException("Begivenheden findes ikke")
            }
        }

        public void GetAll()
        {
            foreach(Event events in Events)
            {
                Console.WriteLine(events);
            }
        }

        public Event GetById(int id)
        {
            if (Events.Contains(id))
            {
                return id
            }
            else 
        }

        public void Update(Event clubEvent)
        {
            throw new NotImplementedException();
        }
    }
}
