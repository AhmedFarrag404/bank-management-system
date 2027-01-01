using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem_DataAccessLayer
{
    public class clsClientsDataAccess
    {
        public static bool GetClientByAccountNumber(string AccountNumber,ref int ClientID, ref string FirstName, ref string LastName, ref string Email, ref string Phone, ref string PinCode, ref decimal Balance)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "select * from Clients where AccountNumber = @AccountNumber AND IsActive = 1";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    ClientID = (int)reader["ClientID"];
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    PinCode = (string)reader["PinCode"];
                    Balance = (decimal)reader["Balance"];
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                IsFound = false;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        public static int AddNewClient(string AccountNumber, string FirstName, string LastName, string Email, string Phone, string PinCode, decimal Balance)
        {
            int ClientID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "INSERT INTO Clients(AccountNumber,FirstName,LastName,Email,Phone,PinCode,Balance)" +
                "Values (@AccountNumber,@FirstName,@LastName,@Email,@Phone,@PinCode,@Balance)" +
                "SELECT SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@PinCode", PinCode);
            command.Parameters.AddWithValue("@Balance", Balance);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int id))
                    ClientID = id;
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
            return ClientID;
        }
        public static bool UpdateClient(string AccountNumber, string FirstName, string LastName, string Email, string Phone, string PinCode)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = @"Update Clients
                       set  FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email,
                            Phone = @Phone,
                            PinCode = @PinCode
                            where AccountNumber = @AccountNumber";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@PinCode", PinCode);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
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
            return (RowsAffected > 0);
        }
        public static bool DeleteClient(string AccountNumber)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "UPDATE Clients SET IsActive = 0 WHERE AccountNumber = @AccountNumber";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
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
            return (RowsAffected > 0);

        }
        public static DataTable GetAllClients()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "SELECT AccountNumber,FirstName + ' ' + LastName as FullName,Phone,Email,PinCode,Balance FROM Clients WHERE IsActive = 1";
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
        public static bool IsClientExist(string AccountNumber)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "SELECT Found = 1  FROM Clients where AccountNumber = @AccountNumber";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isfound = reader.HasRows;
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
            return isfound;
        }
    }
}
