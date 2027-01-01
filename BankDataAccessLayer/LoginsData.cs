using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BankDataAccessLayer
{
    public class LoginsData
    {
        public static void RegisterLogin(int UserID,int Permissions)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "INSERT INTO LoginsRegister (LogDate,UserID,Permissions) VALUES (@LogDate,@UserID,@Permissions)";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LogDate", DateTime.Now);
            command.Parameters.AddWithValue("@UserID",UserID);
            command.Parameters.AddWithValue("@Permissions", Permissions);
            try
            {
                connection.Open();
                object result = command.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }
        }
        public static DataTable GetAllLogins()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = @"SELECT LoginsRegister.LogDate, Users.UserName, LoginsRegister.Permissions 
                            FROM LoginsRegister INNER JOIN Users ON LoginsRegister.UserID = Users.UserID
                            ORDER BY LoginsRegister.LogDate DESC";
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                dt.Load(reader);
                reader.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
    }
}
