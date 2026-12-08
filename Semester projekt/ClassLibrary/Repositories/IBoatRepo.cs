using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public interface IBoatRepo
    {
        void Add(Boat boat);
        Boat GetById(int id);
        List<Boat> GetAll();
        void Update(Boat boat);
        void Delete(int id);
    }
}
