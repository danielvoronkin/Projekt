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
            // User story 1 og 11: et medlem skal have navn, e-mail og telefonnummer
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Navn mangler.");
            }
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("E-mail mangler.");
            }
            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Telefonnummer mangler.");
            }

            Id = _nextId++;
            Name = name;
            Email = email;
            Phone = phone;
            IsAdmin = isAdmin;
        }

        // User story 2: bruges, når medlemslisten skal vises
        public override string ToString()
        {
            return $"{Id}: {Name}, {Email}, tlf. {Phone}";
        }
    }
}
