using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary.Models;

namespace ClassLibrary.Repositories
{
    public interface IEventRepo
    {
        void Add(Event clubEvent);
        Event GetById(int id);
        List<Event> GetAll();
        void Update(Event clubEvent);
        void Delete(int id);
    }
}
