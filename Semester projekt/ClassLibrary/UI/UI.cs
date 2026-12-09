using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary.Models;
using ClassLibrary.Core;
using ClassLibrary.Repositories;

namespace ClassLibrary.UI
{
    public class UI
    {
        private IMemberRepo _memberRepo;
        private IBoatRepo _boatRepo;
        private MemberService _memberService;
        private BoatService _boatService;
        private BookingService _bookingService;
        private EventService _eventService;
        private BlogService _blogService;

        // UI'et får sine repositories fra Program.cs, så det bruger de samme lister som testdataene
        public UI(IMemberRepo memberRepo, IBoatRepo boatRepo, IBookingRepo bookingRepo, IEventRepo eventRepo, IBlogPostRepo blogPostRepo)
        {
            _memberRepo = memberRepo;
            _boatRepo = boatRepo;
            _memberService = new MemberService(memberRepo);
            _boatService = new BoatService(boatRepo);
            _bookingService = new BookingService(bookingRepo);
            _eventService = new EventService(eventRepo);
            _blogService = new BlogService(blogPostRepo);
        }

        public void RunUI()
        {
            // Så æ, ø og å bliver vist rigtigt i konsollen
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Velkommen til Hillerød sejlklub");
            Member currentUser = Login();
            Console.WriteLine($"Du er logget ind som {currentUser.Name}.");
            Console.WriteLine();

            bool running = true;
            while (running)
            {
                ShowMenu(currentUser);
                Console.Write("Vælg: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                // Én try/catch fanger alle fejl og viser fejlmeddelelsen.
                // Det gælder også, hvis man skriver bogstaver, hvor der skal stå et tal
                try
                {
                    switch (choice)
                    {
                        case "1": ShowBoats(); break;
                        case "2": RegisterBoat(); break;
                        case "3": CheckBoat(); break;
                        case "4": BookBoat(currentUser); break;
                        case "5": ShowWhoIsOut(); break;
                        case "6": ReturnBoat(); break;
                        case "7": ShowEvents(); break;
                        case "8": SignUpForEvent(currentUser); break;
                        case "9": ShowBlog(); break;
                        case "10": CreateMember(currentUser); break;
                        case "11": ShowMembers(currentUser); break;
                        case "12": ShowMaintenanceLog(currentUser); break;
                        case "13": CreateRepair(currentUser); break;
                        case "14": RemoveRepair(currentUser); break;
                        case "15": CreateEvent(currentUser); break;
                        case "16": CreatePost(currentUser); break;
                        case "17": EditPost(currentUser); break;
                        case "0": running = false; break;
                        default: ShowError("Ugyldigt valg."); break;
                    }
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
                Console.WriteLine();
            }
        }

        // ------------------------------------------------------------ Login og menu

        // Login med navn og id. Bruger jeres CheckNameAndId og spørger igen, hvis det ikke passer
        private Member Login()
        {
            while (true)
            {
                Console.WriteLine("Indtast venligst dit navn og id for at logge ind:");
                Console.WriteLine("_______________________________________________________________________");
                Console.Write("Navn: ");
                string navn = Console.ReadLine();
                Console.Write("Id: ");

                try
                {
                    int id = int.Parse(Console.ReadLine());
                    _memberRepo.CheckNameAndId(navn, id);
                    return _memberRepo.GetById(id);
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void ShowMenu(Member currentUser)
        {
            Console.WriteLine("=== Hillerød Sejlklub ===");
            Console.WriteLine("1. Se alle både");
            Console.WriteLine("2. Registrer en båd");
            Console.WriteLine("3. Tjek om en båd kan bruges");
            Console.WriteLine("4. Book en båd");
            Console.WriteLine("5. Se hvem der er på tur");
            Console.WriteLine("6. Aflever en båd");
            Console.WriteLine("7. Se begivenheder");
            Console.WriteLine("8. Tilmeld dig en begivenhed");
            Console.WriteLine("9. Læs bloggen");

            // Admin-punkterne vises kun for admin. Services tjekker det også, hvis nogen alligevel skriver tallet
            if (currentUser.IsAdmin)
            {
                Console.WriteLine("--- Admin ---");
                Console.WriteLine("10. Opret medlem");
                Console.WriteLine("11. Se alle medlemmer");
                Console.WriteLine("12. Se vedligeholdelseslog");
                Console.WriteLine("13. Opret reparation");
                Console.WriteLine("14. Fjern reparation");
                Console.WriteLine("15. Opret begivenhed");
                Console.WriteLine("16. Skriv blogopslag");
                Console.WriteLine("17. Rediger blogopslag");
            }
            Console.WriteLine("0. Afslut");
        }

        // ------------------------------------------------------------ Både og bookinger

        // User story 5: liste over både med navn, type, model og motor
        private void ShowBoats()
        {
            Console.WriteLine("--- Både ---");
            foreach (Boat boat in _boatService.GetAllBoats())
            {
                Console.WriteLine(boat);
            }
        }

        // User story 5: registrer en ny båd
        private void RegisterBoat()
        {
            Console.Write("Navn: ");
            string name = Console.ReadLine();

            Console.WriteLine("Type: 1 = Speedbåd, 2 = Sejlbåd, 3 = Kajak, 4 = Robåd");
            Console.Write("Vælg type: ");
            int typeChoice = int.Parse(Console.ReadLine());
            if (typeChoice < 1 || typeChoice > 4)
            {
                throw new ArgumentException("Vælg en type mellem 1 og 4.");
            }
            // Laver tallet om til en bådtype: 1 bliver Speedboat, 2 bliver Sailingboat osv.
            Boat.BoatType type = (Boat.BoatType)(typeChoice - 1);

            Console.Write("Model: ");
            string model = Console.ReadLine();
            Console.Write("Motor: ");
            string engine = Console.ReadLine();
            Console.Write("Længde i meter: ");
            double length = double.Parse(Console.ReadLine());
            Console.Write("Højde i meter: ");
            double height = double.Parse(Console.ReadLine());
            Console.Write("Bredde i meter: ");
            double width = double.Parse(Console.ReadLine());
            Console.Write("Byggeår: ");
            int yearBuilt = int.Parse(Console.ReadLine());

            Boat boat = new Boat(name, type, model, engine, length, height, width, yearBuilt, new List<MaintenanceLogs>(), false);
            _boatService.RegisterBoat(boat);
            Console.WriteLine($"{boat.Name} er registreret med id {boat.Id}.");
        }

        // User story 6: kan båden bruges i et bestemt tidsrum?
        private void CheckBoat()
        {
            ShowBoats();
            Boat boat = ChooseBoat();
            Console.Write("Fra (fx 24-12-2026 14:30): ");
            DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("Til (fx 24-12-2026 18:00): ");
            DateTime end = DateTime.Parse(Console.ReadLine());

            _bookingService.CheckBoatAvailable(boat, start, end);
            Console.WriteLine($"{boat.Name} kan bruges i det tidsrum.");
        }

        // User story 4: book en båd med tid og sted
        private void BookBoat(Member currentUser)
        {
            ShowBoats();
            Boat boat = ChooseBoat();
            Console.Write("Fra (fx 24-12-2026 14:30): ");
            DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("Til (fx 24-12-2026 18:00): ");
            DateTime end = DateTime.Parse(Console.ReadLine());
            Console.Write("Hvor skal du sejle hen? ");
            string destination = Console.ReadLine();

            Booking booking = new Booking(currentUser, boat, start, end, destination, false);
            _bookingService.CreateBooking(booking);
            Console.WriteLine($"{boat.Name} er booket. Dit bookingnummer er {booking.Id}.");
        }

        // User story 3: hvem er på tur, og hvem er ikke kommet tilbage til tiden?
        private void ShowWhoIsOut()
        {
            Console.WriteLine("--- På tur lige nu ---");
            foreach (Booking booking in _bookingService.GetActiveBookings(DateTime.Now))
            {
                Console.WriteLine($"{booking} (bookingnr. {booking.Id})");
            }

            Console.WriteLine("--- Ikke kommet tilbage til tiden ---");
            foreach (Booking booking in _bookingService.GetOverdueBookings(DateTime.Now))
            {
                Console.WriteLine($"{booking} (bookingnr. {booking.Id})");
            }
        }

        // User story 3: marker en båd som afleveret
        private void ReturnBoat()
        {
            Console.Write("Bookingnummer: ");
            int bookingId = int.Parse(Console.ReadLine());

            _bookingService.ReturnBoat(bookingId);
            Console.WriteLine("Båden er afleveret.");
        }

        // Finder den båd, brugeren vælger, ud fra dens id
        private Boat ChooseBoat()
        {
            Console.Write("Bådens id: ");
            int boatId = int.Parse(Console.ReadLine());

            Boat boat = _boatRepo.GetById(boatId);
            if (boat == null)
            {
                throw new ArgumentException($"Der findes ingen båd med id {boatId}.");
            }
            return boat;
        }

        // ------------------------------------------------------------ Begivenheder og blog

        // User story 9: medlemmerne kan se begivenhederne
        private void ShowEvents()
        {
            Console.WriteLine("--- Begivenheder ---");
            foreach (Event clubEvent in _eventService.GetAllEvents())
            {
                Console.WriteLine(clubEvent);
            }
        }

        // User story 8: tilmeld dig en begivenhed
        private void SignUpForEvent(Member currentUser)
        {
            ShowEvents();
            Console.Write("Begivenhedens id: ");
            int eventId = int.Parse(Console.ReadLine());

            _eventService.SignUp(eventId, currentUser);
            Console.WriteLine("Du er tilmeldt.");
        }

        // User story 13: alle kan læse bloggen
        private void ShowBlog()
        {
            Console.WriteLine("--- Blog ---");
            foreach (BlogPost post in _blogService.GetAllPosts())
            {
                Console.WriteLine(post);
            }
        }

        // ------------------------------------------------------------ Admin

        // User story 1: opret et nyt medlem
        private void CreateMember(Member currentUser)
        {
            Console.Write("Navn: ");
            string name = Console.ReadLine();
            Console.Write("E-mail: ");
            string email = Console.ReadLine();
            Console.Write("Telefon: ");
            string phone = Console.ReadLine();
            Console.Write("Skal medlemmet være admin? (j/n): ");
            bool isAdmin = Console.ReadLine() == "j";

            Member member = _memberService.CreateMember(currentUser, name, phone, email, isAdmin);
            Console.WriteLine($"{member.Name} er oprettet med id {member.Id}.");
        }

        // User story 2 og 11: se alle medlemmer
        private void ShowMembers(Member currentUser)
        {
            Console.WriteLine("--- Medlemmer ---");
            foreach (Member member in _memberService.GetAllMembers(currentUser))
            {
                Console.WriteLine(member);
            }
        }

        // User story 7: se vedligeholdelsesloggen for en båd
        private void ShowMaintenanceLog(Member currentUser)
        {
            ShowBoats();
            Console.Write("Bådens id: ");
            int boatId = int.Parse(Console.ReadLine());

            Console.WriteLine("--- Vedligeholdelseslog ---");
            foreach (MaintenanceLogs log in _boatService.GetMaintenanceLog(currentUser, boatId))
            {
                Console.WriteLine(log);
            }
        }

        // User story 12 og 10: opret en reparation med beskrivelse
        private void CreateRepair(Member currentUser)
        {
            ShowBoats();
            Console.Write("Bådens id: ");
            int boatId = int.Parse(Console.ReadLine());
            Console.Write("Hvad skal repareres? ");
            string description = Console.ReadLine();

            MaintenanceLogs repair = _boatService.CreateRepair(currentUser, boatId, description);
            Console.WriteLine($"Reparationen er oprettet med id {repair.Id}.");
        }

        // User story 10: fjern en reparation fra loggen
        private void RemoveRepair(Member currentUser)
        {
            Console.Write("Bådens id: ");
            int boatId = int.Parse(Console.ReadLine());
            Console.Write("Reparationens id: ");
            int repairId = int.Parse(Console.ReadLine());

            _boatService.RemoveRepair(currentUser, boatId, repairId);
            Console.WriteLine("Reparationen er fjernet.");
        }

        // User story 9: opret en begivenhed
        private void CreateEvent(Member currentUser)
        {
            Console.Write("Navn: ");
            string name = Console.ReadLine();
            Console.Write("Beskrivelse: ");
            string description = Console.ReadLine();
            Console.Write("Start (fx 24-12-2026 14:30): ");
            DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("Slut (fx 24-12-2026 18:00): ");
            DateTime end = DateTime.Parse(Console.ReadLine());

            Event clubEvent = _eventService.CreateEvent(currentUser, name, description, start, end);
            Console.WriteLine($"Begivenheden er oprettet med id {clubEvent.Id}.");
        }

        // User story 13: skriv et nyt blogopslag
        private void CreatePost(Member currentUser)
        {
            Console.Write("Titel: ");
            string title = Console.ReadLine();
            Console.Write("Tekst: ");
            string text = Console.ReadLine();

            BlogPost post = _blogService.CreatePost(currentUser, title, text);
            Console.WriteLine($"Opslaget er oprettet med id {post.Id}.");
        }

        // User story 13: rediger et gammelt blogopslag
        private void EditPost(Member currentUser)
        {
            ShowBlog();
            Console.Write("Opslagets id: ");
            int postId = int.Parse(Console.ReadLine());
            Console.Write("Ny titel: ");
            string title = Console.ReadLine();
            Console.Write("Ny tekst: ");
            string text = Console.ReadLine();

            _blogService.EditPost(currentUser, postId, title, text);
            Console.WriteLine("Opslaget er opdateret.");
        }

        // ------------------------------------------------------------ Fejlbeskeder med rød tekst

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Fejl: " + message);
            Console.ResetColor();
        }
    }
}