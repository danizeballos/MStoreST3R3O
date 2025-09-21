using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace St3r3oDAO.Model
{
    public class Employee:BaseTable
    {
        public int Id { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string userName { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; } 

    }
}
