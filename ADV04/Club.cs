using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV5
{
    public class Club
    {
        public int ClubID { get; set; }
        public String ClubName { get; set; }
        List<Employee> Members;
        public void AddMember(Employee E)
        {
            Members.Add(E);
            E.Subscribe(RemoveMember);
        }
        public void RemoveMember (object sender, EmployeeLayOffEventArgs e)
        {
      
            if(e.Cause == LayOffCause.VacationStock && sender is not BoardMember)
            {
                Members.Remove((Employee)sender);
            }
        }
    }
}
