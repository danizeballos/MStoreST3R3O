using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using St3r3oDAO.Model;
using St3r3oDAO.Interfaces;
using System.Data.SqlClient;
using System.Data;

namespace St3r3oDAO.Implementation
{
    public class InstrumentTypeImpl : BaseImpl, IInstrumentType
    {
        public int Delete(InstrumentType t)
        {
            string query = @"UPDATE InstrumentType SET status=0, lastUpdate=CURRENT_TIMESTAMP, userID=@userID
                             WHERE id=@id";
            SqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@id", t.Id);
            command.Parameters.AddWithValue("@userID", SessionClass.sessionUserID);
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

        public InstrumentType Get(byte id)
        {
            InstrumentType t = null;
            string query = @"SELECT id, name, description, status, registerDate, ISNULL(lastUpdate, CURRENT_TIMESTAMP), userID
                             FROM InstrumentType
                             WHERE id=@id";
            SqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = null;
            try
            {
                reader = ExecuteDataReaderCommand(command);
                while (reader.Read())
                {
                    t = new InstrumentType(int.Parse(reader[0].ToString()), reader[1].ToString(), reader[2].ToString(), byte.Parse(reader[3].ToString()), DateTime.Parse(reader[4].ToString()), DateTime.Parse(reader[5].ToString()), int.Parse(reader[5].ToString()));
                }
            }
            catch (Exception ex)
            {
                //Log
                throw ex;
            }
            finally
            {
                command.Connection.Close();
                reader.Close();
            }
            return t;
        }

        public int Insert(InstrumentType t)
        {
            string query = @"INSERT INTO InstrumentType( name, description, userId)
                            VALUES ( @name, @description, @userId)";
            SqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@name", t.Name);
            command.Parameters.AddWithValue("@description", t.Description);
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
            string query = @"SELECT id,id as 'NRO', name AS 'Tipo de Instrumento', description as 'Descripcion',registerDate AS  'Fecha Creación'
                             FROM instrumentType    WHERE status=1";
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

        public int Update(InstrumentType t)
        {
            string query = @"UPDATE InstrumentType SET name=@name, lastUpdate=CURRENT_TIMESTAMP, userID=@userID
                            WHERE id=@id";
            SqlCommand command = CreateBasicCommand(query);
            command.Parameters.AddWithValue("@name", t.Name);
            command.Parameters.AddWithValue("@userID", SessionClass.sessionUserID);
            command.Parameters.AddWithValue("@id", t.Id);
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
    }

}
