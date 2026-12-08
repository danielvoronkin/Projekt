using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary.Models;
using ClassLibrary.Repositories;

namespace ClassLibrary.Core
{
    public class BookingService
    {
        private IBookingRepo _bookingRepo;

        //Dependency Injection
        public BookingService(IBookingRepo bookingRepo)
        {
            _bookingRepo = bookingRepo;
        }
        public void CreateBooking(Booking booking)
        {
            // Regel 1: slut skal være før start
            if (booking.EndTime <= booking.StartTime)
            {
                throw new InvalidOperationException("Sluttidspunktet skal være efter starttidspunktet.");
            }

            //Regel 2: båden må ikke have uløste fejl
            if (booking.Boat.HasOpenIssues)
            {
                throw new InvalidOperationException("Båden har uløste fejl og kan ikke sejle.");
            }

            //Regel 3: båden må ikke være booket i samme tidsrum
            foreach(Booking existing in _bookingRepo.GetAll())
            {
                if (existing.Boat.Id == booking.Boat.Id)
                {
                    if (booking.StartTime < existing.EndTime && booking.EndTime > existing.StartTime)
                    {
                        throw new InvalidOperationException("Båden er booket i dette tidsrum");
                    }
                }
            }

            // Hvis alle regler er overholdt gemmes bookingen i repo
            _bookingRepo.Add(booking);
        }
        public List<Booking> GetActiveBookings(DateTime currentTime)
        {
            return _bookingRepo.GetAll().Where(x => x.StartTime <= currentTime && currentTime<=x.EndTime).ToList();
        }
    }
}
