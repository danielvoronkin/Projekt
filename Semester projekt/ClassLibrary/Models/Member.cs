using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsAdmin { get; private set; }

        public Member(int id, string name, string email, string phone,bool isAdmin)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
            IsAdmin=isAdmin
        }
    }
}
