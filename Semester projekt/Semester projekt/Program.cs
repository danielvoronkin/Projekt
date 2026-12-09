using ClassLibrary.UI;
using ClassLibrary.Core;
using ClassLibrary.Models;
using ClassLibrary.Repositories;
DateTime start = new DateTime(2026, 11, 23, 14, 0, 0);
Member Daniel = new Member("Daniel Voronkin", "daniel", "22222222", true);
MaintenanceLogs m1 = new MaintenanceLogs(start, "Ødelagt", false, Daniel);
List<MaintenanceLogs> båd1M = new List<MaintenanceLogs>();
båd1M.Add(m1);
Boat boat1 = new Boat("båd1", Boat.BoatType.Speedboat, "audi", "stor", 2.0,2.5,2.0, 2005, båd1M,true);
UI test = new UI();

test.RunUI();
