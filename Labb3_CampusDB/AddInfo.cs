using Labb3_CampusDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_CampusDB
{
    internal class AddInfo
    {
        internal static int AddStaff(string firstName, string lastName, string personalNumber, int roleId)
        {
            // Skapa en ny lärare
            using (var context = new CampusDbContext())
            {
                var newStaff = new Staff
                {
                    FirstName = firstName,
                    LastName = lastName,
                    PersonalNumber = personalNumber,
                    RoleId = roleId
                };

                // Lägg till objektet i context OCH spara 
                context.Staff.Add(newStaff);
                context.SaveChanges();

                return newStaff.StaffId;
            }
        }

    }
               

         
}
