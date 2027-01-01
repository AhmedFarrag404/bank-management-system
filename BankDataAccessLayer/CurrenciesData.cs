using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace BankDataAccessLayer
{
    public class CurrenciesData
    {
        public static DataTable GetAllCurrencies()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "select Country,CurrencyCode as Code,CurrencyName as Name,Rate as RatePerUSD from Currencies Order by Country";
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
        public static bool GetCurrencyByCode(string Code, ref string Country, ref string Name, ref decimal RatePerUSD)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "select * from Currencies where CurrencyCode = @CurrencyCode";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CurrencyCode", Code);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    Country = (string)reader["Country"];
                    Name = (string)reader["CurrencyName"];
                    RatePerUSD = (decimal)reader["Rate"];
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
        public static bool GetLastUpdate(out DateTime lastUpdate)
        {
            lastUpdate = default;
            bool isFound = false;

            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.connectionString);

            SqlCommand command = new SqlCommand(
                "SELECT MAX(LastUpdate) FROM Currencies", connection);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    lastUpdate = (DateTime)result;
                    isFound = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                command.Dispose();
                connection.Close();
                connection.Dispose();
            }

            return isFound;
        }
        public static void AddOrUpdateCurrency(string code,string country,string name,decimal rate,DateTime lastUpdate)
        {
            SqlConnection connection =
                new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"
        IF EXISTS (SELECT 1 FROM Currencies WHERE CurrencyCode = @Code)
        BEGIN
            UPDATE Currencies
            SET Rate = @Rate,
                LastUpdate = @LastUpdate
            WHERE CurrencyCode = @Code;
        END
        ELSE
        BEGIN
            INSERT INTO Currencies
                (CurrencyCode, Country, CurrencyName, Rate, LastUpdate)
            VALUES
                (@Code, @Country, @Name, @Rate, @LastUpdate);
        END";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Code", code);
            command.Parameters.AddWithValue("@Country", country);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Rate", rate);
            command.Parameters.AddWithValue("@LastUpdate", lastUpdate);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                command.Dispose();
                connection.Close();
                connection.Dispose();
            }
        }
        public static bool IsCurrencyExist(string code)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = "SELECT Found = 1  FROM Currencies where CurrencyCode = @CurrencyCode";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CurrencyCode", code);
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
