using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public class BookingRepo : IBookingRepo
    {
        private List<Booking> Bookings = new List<Booking>();
        public void Add(Booking booking)
        {
            Bookings.Add(booking);
        }

        public void Delete(int id)
        {
            Booking booking = GetById(id);
            if (booking != null)
            {
                Bookings.Remove(booking);
            }
            else
            {
                throw new InvalidOperationException("Bookingen findes ikke");
            }
        }

        public List<Booking> GetAll()
        {
            return Bookings.ToList();
        }

        public Booking GetById(int id)
        {
            foreach(Booking booking in Bookings)
            {
                if (booking.Id == id)
                {
                    return booking;
                }
            }
            return null;
        }

        public void Update(Booking booking)
        {
            Booking oldBooking = GetById(booking.Id);

            if (oldBooking != null) ;
            {
                Bookings.Remove(oldBooking);
                Bookings.Add(booking);
            }
        }
    }
}
