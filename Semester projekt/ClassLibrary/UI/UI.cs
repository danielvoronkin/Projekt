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
        public void RunUI()
        {

                Console.WriteLine("Velkommen til Hillerød sejlklub");
                Console.WriteLine("Indstast venligst dit navn og id for at logge ind:");
                Console.WriteLine("_______________________________________________________________________");
                Console.WriteLine("Navn: ");
                string navn = Console.ReadLine();

                Console.WriteLine("Id: ");
                int id = int.Parse(Console.ReadLine());
                _memberRepo.CheckNameAndId(navn, id);
            

        }
        
    }
}
