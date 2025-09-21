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
    public class ClientImpl : BaseImpl, IClient
    {
        public int Delete(Client t)
        {
            throw new NotImplementedException();
        }

        public int Insert(Client t)
        {
                string query = @"INSERT INTO Client(firstName, lastName, documentNumber)
                                VALUES (@firstName, @lastName, @documentNumber)";
                SqlCommand command = CreateBasicCommand(query);
                command.Parameters.AddWithValue("@firstName", t.FirstName);
                command.Parameters.AddWithValue("@lastName", t.LastName);
                command.Parameters.AddWithValue("@documentNumber", t.DocumentNumber);
                command.Parameters.AddWithValue("@userId", SessionClass.sessionUserID);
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
            string query = @"SELECT id, id AS 'NRO', firstName AS 'Nombre', lastName AS 'Apellido', documentNumber AS 'Numero de documento'
                            FROM Client WHERE status=1";
            SqlCommand command = CreateBasicCommand(query);
            try
            {
                return ExecuteDataTableCommand(command);
            }
            catch (Exception ex)
            {
                //Log
                throw ex;
            }
        }

        public int Update(Client t)
        {
            throw new NotImplementedException();
        }
    }
}
