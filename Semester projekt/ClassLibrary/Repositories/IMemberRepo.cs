using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public interface IMemberRepo
    {
        void Add(Member member);
        Member GetById(int id);
        List<Member> GetAll();
        void Update(Member member);
        void Delete(int id);
        void CheckNameAndId(string name, int id);
    }
}
