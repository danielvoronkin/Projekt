using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public interface IBookingRepo
    {
        void Add(Booking booking);
        Event GetById(int id);
        List<Booking> GetAll();
        void Update(Booking booking);
        void Delete(int id);
    }
}
