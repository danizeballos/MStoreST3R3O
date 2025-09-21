using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace St3r3oDAO.Model
{
    public class Client:BaseTable
    {
        public int Id { get; set; }
        public string DocumentNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Client(int id, string documentNumber, string firstName, string lastName)
        {
            Id = id;
            DocumentNumber = documentNumber;
            FirstName = firstName;
            LastName = lastName;
        }

        public Client( string firstName, string lastName, string documentNumber, int userId):base(userId)
        {
            DocumentNumber = documentNumber;
            FirstName = firstName;
            LastName = lastName;
        }
    }
}
