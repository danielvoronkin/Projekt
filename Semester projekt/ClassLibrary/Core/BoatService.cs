using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary.Models;
using ClassLibrary.Repositories;

namespace ClassLibrary.Core
{
    public class BoatService
    {
        private IBoatRepo _boatRepo;

        public BoatService(IBoatRepo boatRepo)
        {
            _boatRepo = boatRepo;
        }

        // User story 5: registrer en ny båd
        public void RegisterBoat(Boat boat)
        {
            if (string.IsNullOrWhiteSpace(boat.Name))
            {
                throw new ArgumentException("Båden skal have et navn.");
            }
            _boatRepo.Add(boat);
        }

        // User story 5: liste over alle både
        public List<Boat> GetAllBoats()
        {
            return _boatRepo.GetAll();
        }

        // User story 7: admin kan se vedligeholdelsesloggen for en båd
        public List<MaintenanceLogs> GetMaintenanceLog(Member actingMember, int boatId)
        {
            CheckAdmin(actingMember);
            Boat boat = GetBoat(boatId);
            return boat.GetMaintenanceLogs();
        }

        // User story 12: admin opretter en reparation med beskrivelse
        // User story 10: findes reparationen allerede, kaster Boat en fejl
        public MaintenanceLogs CreateRepair(Member actingMember, int boatId, string description)
        {
            CheckAdmin(actingMember);
            Boat boat = GetBoat(boatId);

            MaintenanceLogs repair = new MaintenanceLogs(DateTime.Now, description, false, actingMember);
            boat.AddMaintenanceLog(repair);
            return repair;
        }

        // User story 10: admin fjerner en gammel reparation
        public void RemoveRepair(Member actingMember, int boatId, int repairId)
        {
            CheckAdmin(actingMember);
            Boat boat = GetBoat(boatId);
            boat.RemoveMaintenanceLog(repairId);
        }

        // Finder båden, eller kaster en fejl, hvis den ikke findes
        private Boat GetBoat(int boatId)
        {
            Boat boat = _boatRepo.GetById(boatId);
            if (boat == null)
            {
                throw new ArgumentException($"Der findes ingen båd med id {boatId}.");
            }
            return boat;
        }

        // Kun admin må se og ændre vedligeholdelsesloggen
        private void CheckAdmin(Member actingMember)
        {
            if (actingMember == null || !actingMember.IsAdmin)
            {
                throw new ArgumentException("Kun admin har adgang til vedligeholdelsesloggen.");
            }
        }
    }
}
