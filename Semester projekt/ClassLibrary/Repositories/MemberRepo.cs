using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    
    public class MemberRepo : IMemberRepo
    {
        private Dictionary<int,Member> _members = new Dictionary<int,Member>();

        public Member CreateMember(Member member,int id, string name, string phone, string email)
        {
            if (member.IsAdmin == true)
            {

            }
        }
        public void Add(Member member)
        {
            _members.Add(member.Id, member);
        }

        public void Delete(int id)
        {
            _members.Remove(id);
        }

        public List<Member> GetAll()
        {
            return _members.Values.ToList();
        }

        public Member GetById(int id)
        {
            if (_members.ContainsKey(id))
            {
                return _members[id];
            }
            return null;
        }

        public void Update(Member member)
        {
            if (_members.ContainsKey(member.Id))
            {
                _members[member.Id] = member;
            }
        }
    }
}
