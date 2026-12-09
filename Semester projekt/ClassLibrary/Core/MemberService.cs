using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary.Models;
using ClassLibrary.Repositories;

namespace ClassLibrary.Core
{
    public class MemberService
    {
        private IMemberRepo _memberRepo;

        public MemberService(IMemberRepo memberRepo)
        {
            _memberRepo = memberRepo;
        }
        public Member CreateMember(Member actingMember, string name, string phone, string email, bool isAdmin)
        {
            if (actingMember == null || !actingMember.IsAdmin)
            {
                throw new ArgumentException("Kun admin må oprette medlemmer.");
            }
            // User story 1 og 11: Member-konstruktøren kaster en fejl, hvis navn, e-mail eller telefon mangler
            Member member = new Member(name, email, phone, isAdmin);
            // User story 1: MemberRepo kaster en fejl, hvis medlemmet allerede findes
            _memberRepo.Add(member);
            return member;
        }

        // User story 2 og 11: admin kan se listen over alle medlemmer
        public List<Member> GetAllMembers(Member actingMember)
        {
            if (actingMember == null || !actingMember.IsAdmin)
            {
                throw new ArgumentException("Kun admin må se medlemslisten.");
            }
            return _memberRepo.GetAll();
        }
        
    }
}
