using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    
    public class MemberRepo : IMemberRepo
    {
        private Dictionary<int,Member> _members = new Dictionary<int,Member>();

        public void Add(Member member)
        {
            foreach (Member m in _members.Values)
            {
                if (m.Id == member.Id || m.Email == member.Email)
                {
                    throw new ArgumentException("Medlemmet findes allerede.");
                }
            }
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

        public void CheckNameAndId(string name, int id)
        {
            Member member = GetById(id);
            if(member == null)
            {
                throw new ArgumentException($"Der findes intet medlem med id {id}");
            }
            if (member.Name.ToLower() != name.ToLower())
            {
                throw new ArgumentException($"Navnet passer ikke til id:{id}");
            }
        }
    }
}
