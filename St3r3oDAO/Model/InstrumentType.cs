using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace St3r3oDAO.Model
{
    public class InstrumentType:BaseTable
    {
       public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public InstrumentType(int id, string name, string description, byte status, DateTime registerDate, DateTime lastUpdate, int employeeId)
            :base(status, registerDate, lastUpdate, employeeId)
        {
            Id = id;
            Name = name;
            Description = description;
        }

        public InstrumentType(string name, string description, int employeeId)
            :base(employeeId)
        {
            Name = name;
            Description = description;
        }

        public InstrumentType()
        {

        }
    }
}
