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
            throw new NotImplementedException();
        }

        public List<Event> GetAll()
        {
            throw new NotImplementedException();
        }

        public Event GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Event clubEvent)
        {
            throw new NotImplementedException();
        }
    }
}
