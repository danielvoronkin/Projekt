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


    }
}
