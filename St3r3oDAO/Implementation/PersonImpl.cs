using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using St3r3oDAO.Model;
using St3r3oDAO.Interfaces;
using System.Data;
using System.Data.SqlClient;



namespace St3r3oDAO.Implementation
{
    public class PersonImpl : BaseImpl, IPerson
    {
        public int Delete(Person t)
        {
            throw new NotImplementedException();
        }

        public int Insert(Person t)
        {
            string query = @"INSERT INTO Person(id, documentNumber, documentType, firstName, lastName, address, phone, email)
                             VALUES (@documentNumber, @documentType, @firstName, @lastName, @address, @phone, @email)";
            SqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@documentNumber", t.DocumentNumber);
            command.Parameters.AddWithValue("@documentType", t.DocumentType);
            command.Parameters.AddWithValue("@firstName", t.FirstName);
            command.Parameters.AddWithValue("@lastName", t.LastName);
            command.Parameters.AddWithValue("@address", t.Address);
            command.Parameters.AddWithValue("@phone", t.Phone);
            command.Parameters.AddWithValue("@email", t.Email);
            try
            {
                return ExecuteBasicCommand(command);
            }
            catch (Exception ex)
            {
                //Log
                throw ex;
            }
        }

        public DataTable Select()
        {
            throw new NotImplementedException();
        }

        public int Update(Person t)
        {
            throw new NotImplementedException();
        }
    }
}
