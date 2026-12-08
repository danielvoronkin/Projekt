using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class Member
    {
        private static int _nextId= 1;
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsAdmin { get; private set; }

        public Member( string name, string email, string phone,bool isAdmin)
        {
            Id = _nextId++;
            Name = name;
            Email = email;
            Phone = phone;
            IsAdmin = isAdmin;
        }
    }
}
