using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace St3r3oDAO.Model
{
    public class Instrument: BaseTable
    {
        public int Id { get; set; }
        public int instrumentTypeId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public float Price { get; set; }
        public int Stock { get; set; }

        public Instrument(int id, int instrumentTypeId, string code, string name, string description, float price, int stock, byte status, DateTime registerDate, DateTime lastUpdate, int employeeId)
            :base(status, registerDate, lastUpdate, employeeId)
        {
            Id = id;
            this.instrumentTypeId = instrumentTypeId;
            Code = code;
            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
        }

        public Instrument(int instrumentTypeId, string code, string name, string description, float price, int stock, int employeeId)
            :base(employeeId)
        {
            this.instrumentTypeId = instrumentTypeId;
            Code = code;
            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
        }
    }
}
