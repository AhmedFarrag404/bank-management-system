using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BankDataAccessLayer
{
    public class UserData
    {
        public static bool GetUserByUserName(string UserName,ref int UserID, ref string FirstName, ref string LastName, ref string Email, ref string Phone, ref string Password, ref int Permissions)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "SELECT * FROM Users WHERE UserName = @UserName AND IsActive = 1";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int) reader["UserID"];
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    Password = (string)reader["Password"];
                    Permissions = (int)reader["Permissions"];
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
        public static int AddNewUser(string UserName, string FirstName, string LastName, string Email, string Phone, string Password, int Permissions)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "INSERT INTO Users (UserName,FirstName,LastName,Email,Phone,Password,Permissions)" +
                "Values (@UserName,@FirstName,@LastName,@Email,@Phone,@Password,@Permissions)" +
                "SELECT SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@Permissions", Permissions);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int id))
                    UserID = id;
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
            return UserID;
        }
        public static bool UpdateUser(string UserName, string FirstName, string LastName, string Email, string Phone, string Password, int Permissions)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = @"Update Users
                       set  FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email,
                            Phone = @Phone,
                            Password = @Password,
                            Permissions = @Permissions                           
                            where UserName = @UserName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@Permissions", Permissions);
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
        public static bool DeleteUser(string UserName)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "UPDATE Users SET IsActive = 0 WHERE UserName = @UserName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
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
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "SELECT UserName,FirstName + ' ' + LastName as FullName,Phone,Email,Permissions FROM Users WHERE IsActive = 1";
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
        public static bool IsUserExist(string UserName)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "SELECT Found = 1  FROM Users where UserName = @UserName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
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
        public static bool AnyUserExists()
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            SqlCommand command = new SqlCommand("SELECT TOP 1 1 FROM Users", connection);
            try
            {
                connection.Open();
                found = command.ExecuteScalar() != null;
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
            return found;
        }
    }
}
