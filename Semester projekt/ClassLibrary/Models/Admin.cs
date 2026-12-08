using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class Admin : Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public Admin(int id, string name, string email, string phone) : base(id,name,email,phone)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
        }
    }
}
