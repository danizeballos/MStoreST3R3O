using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace St3r3oDAO.Model
{
    public class Person
    {
        public int Id { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Person(int id, string documentNumber, string documentType, string firstName, string lastName, string address, string phone, string email)
        {
            Id = id;
            DocumentNumber = documentNumber;
            DocumentType = documentType;
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            Phone = phone;
            Email = email;
        }

        public Person(string documentNumber, string documentType, string firstName, string lastName, string adress, string phone, string email)
        {
            DocumentNumber = documentNumber;
            DocumentType = documentType;
            FirstName = firstName;
            LastName = lastName;
            Address = adress;
            Phone = phone;
            Email = email;
        }
        public Person()
        {

        }
    }
}
