using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace St3r3oDAO.Model
{
    public class BaseTable
    {
        public byte Status { get; set; }
        public DateTime RegisterDate { get; set; }
        public DateTime LastUpdate { get; set; }
        public int UserId { get; set; }

        public BaseTable(byte status, DateTime registerDate, DateTime lastUpdate, int userId)
        {
            Status = status;
            RegisterDate = registerDate;
            LastUpdate = lastUpdate;
            UserId= userId;
        }

        public BaseTable(int userId)
        {
            UserId = userId;
        }

        public BaseTable()
        {

        }
    }
}
