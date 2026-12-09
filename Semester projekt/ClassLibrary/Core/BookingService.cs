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
            // User story 4: der skal være et medlem, en båd og en lokalitet
            if (booking.Member == null || booking.Boat == null)
            {
                throw new InvalidOperationException("Bookingen mangler et medlem eller en båd.");
            }
            if (string.IsNullOrWhiteSpace(booking.Destination))
            {
                throw new InvalidOperationException("Du skal vælge en lokalitet.");
            }

            // Regel 1: slut skal være efter start
            if (booking.EndTime <= booking.StartTime)
            {
                throw new InvalidOperationException("Sluttidspunktet skal være efter starttidspunktet.");
            }

            // Regel 2 og 3 ligger nu i CheckBoatAvailable, så de også kan bruges alene (user story 6)
            CheckBoatAvailable(booking.Boat, booking.StartTime, booking.EndTime);

            // Hvis alle regler er overholdt gemmes bookingen i repo
            _bookingRepo.Add(booking);
        }

        // User story 6: kan båden bruges i det tidsrum? Kaster en fejl, hvis den ikke kan
        public void CheckBoatAvailable(Boat boat, DateTime startTime, DateTime endTime)
        {
            //Regel 2: båden må ikke have uløste fejl
            if (boat.HasOpenIssues)
            {
                throw new InvalidOperationException("Båden har uløste fejl og kan ikke sejle.");
            }

            //Regel 3: båden må ikke være booket i samme tidsrum (user story 3)
            foreach(Booking existing in _bookingRepo.GetAll())
            {
                if (existing.Boat.Id == boat.Id)
                {
                    if (startTime < existing.EndTime && endTime > existing.StartTime)
                    {
                        throw new InvalidOperationException("Båden er allerede booket i dette tidsrum.");
                    }
                }
            }
        }

        // User story 3: hvem er på tur lige nu? En båd, der er afleveret, er ikke på tur
        public List<Booking> GetActiveBookings(DateTime currentTime)
        {
            return _bookingRepo.GetAll().Where(x => x.StartTime <= currentTime && currentTime<=x.EndTime && !x.IsReturned).ToList();
        }

        // User story 3: hvem er ikke kommet tilbage til tiden? Efter dem skal der måske sendes en eftersøgning
        public List<Booking> GetOverdueBookings(DateTime currentTime)
        {
            return _bookingRepo.GetAll().Where(x => x.IsOverdue(currentTime)).ToList();
        }

        // User story 3: når båden er tilbage, bliver bookingen markeret som afleveret
        public void ReturnBoat(int bookingId)
        {
            Booking booking = _bookingRepo.GetById(bookingId);
            if (booking == null)
            {
                throw new InvalidOperationException("Bookingen findes ikke.");
            }
            booking.IsReturned = true;
            _bookingRepo.Update(booking);
        }
    }
}
