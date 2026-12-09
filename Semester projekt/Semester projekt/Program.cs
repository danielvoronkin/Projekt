using ClassLibrary.UI;
using ClassLibrary.Models;
using ClassLibrary.Repositories;

// Repositories oprettes kun én gang. UI'et får de samme repositories, så det kan se testdataene
MemberRepo memberRepo = new MemberRepo();
BoatRepo boatRepo = new BoatRepo();
BookingRepo bookingRepo = new BookingRepo();
EventRepo eventRepo = new EventRepo();
BlogPostRepo blogPostRepo = new BlogPostRepo();

// ------------------------------------------------------------ Testdata
// Den første admin skal oprettes direkte i koden, ellers er der ingen, der må oprette medlemmer
DateTime start = new DateTime(2026, 11, 23, 14, 0, 0);
Member Daniel = new Member("Daniel Voronkin", "daniel", "22222222", true);
Member bo = new Member("Bo Hansen", "bo@mail.dk", "87654321", false);
memberRepo.Add(Daniel);
memberRepo.Add(bo);

// båd1 har en uløst reparation, så den kan ikke bookes (user story 6)
MaintenanceLogs m1 = new MaintenanceLogs(start, "Ødelagt", false, Daniel);
List<MaintenanceLogs> båd1M = new List<MaintenanceLogs>();
båd1M.Add(m1);
Boat boat1 = new Boat("båd1", Boat.BoatType.Speedboat, "audi", "stor", 2.0,2.5,2.0, 2005, båd1M,true);
Boat sailboat = new Boat("Havørnen", Boat.BoatType.Sailingboat, "Folkebåd", "Ingen motor", 7.6, 1.2, 2.2, 1985, new List<MaintenanceLogs>(), false);
Boat kayak = new Boat("Mågen", Boat.BoatType.Kayak, "Tasman", "Ingen motor", 5.2, 0.4, 0.6, 2019, new List<MaintenanceLogs>(), false);
boatRepo.Add(boat1);
boatRepo.Add(sailboat);
boatRepo.Add(kayak);

// Bo er på tur lige nu, og Daniel er ikke kommet tilbage til tiden (user story 3)
bookingRepo.Add(new Booking(bo, kayak, DateTime.Now.AddHours(-1), DateTime.Now.AddHours(2), "Esrum Sø", false));
bookingRepo.Add(new Booking(Daniel, sailboat, DateTime.Now.AddHours(-5), DateTime.Now.AddHours(-1), "Arresø", false));

eventRepo.Add(new Event("Standerhejsning", "Sæsonstart med morgenmad", new DateTime(2027, 4, 17, 10, 0, 0), new DateTime(2027, 4, 17, 13, 0, 0), new List<Member>()));
blogPostRepo.Add(new BlogPost("Velkommen", "Velkommen til sejlklubbens nye system.", Daniel));

// ------------------------------------------------------------ Start UI'et
Console.WriteLine("Testbrugere: Daniel Voronkin med id 1 (admin) og Bo Hansen med id 2");
UI ui = new UI(memberRepo, boatRepo, bookingRepo, eventRepo, blogPostRepo);
ui.RunUI();
