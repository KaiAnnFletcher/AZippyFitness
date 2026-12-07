using Microsoft.AspNetCore.Mvc;
using AZippyFitness.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AZippyFitness.Controllers
{
    public class TestDBCreate : Controller
    {
        private MemberDbContext _context;

        public TestDBCreate(MemberDbContext _memberContext)
        {
             _context=_memberContext;
        }
        public IActionResult ListMembers()
        {


            /*var membersList = _context.Database.ExecuteSqlRaw(@"SELECT Members.*,Membershiptypes.MembershipTypeDescription,MembershipStatuses.MembershipStatusDescription
FROM Members,MembershipStatuses,Membershiptypes 
WHERE Members.MembershipTypeId=Membershiptypes.MembershipTypeId AND Members.MembershipStatusId=MembershipStatuses.MembershipStatusId;");*/

            var memberList = (from m in _context.Members
                              join ms in _context.MembershipStatuses on m.MembershipStatusId equals ms.MembershipStatusId
                              join mt in _context.Membershiptypes on m.MembershipTypeId equals mt.MembershipTypeId
                              select new
                              {
                                  m.FirstName,
                                  m.LastName,
                                  m.City,
                                  ms.MembershipStatusDescription,
                                  mt.MembershipTypeDescription
                              }).ToList();

          
          ViewBag.MemberList = memberList;
            return View();
            
        }
    }
}
