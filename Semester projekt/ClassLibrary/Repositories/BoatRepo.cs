using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public class BoatRepo : IBoatRepo
    {
        private List<Boat> Boats = new List<Boat>();
        public void Add(Boat boat)
        {
            Boats.Add(boat);
        }

        public void Delete(int id)
        {
            Boat boat = GetById(id);
            if (boat != null)
            {
                Boats.Remove(boat);
            }
        }

        public List<Boat> GetAll()
        {
            return Boats.ToList();
        }

        public Boat GetById(int id)
        {
            foreach(Boat boat in Boats)
            {
                if (boat.Id == id)
                {
                    return boat;
                }
            }
            return null;
        }

        public void Update(Boat boat)
        {
            Boat oldBoat = GetById(boat.Id);
            if (oldBoat != null)
            {
                Boats.Remove(oldBoat);
                Boats.Add(boat);
            }
        }
    }
}
