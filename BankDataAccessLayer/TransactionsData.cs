using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Principal;
using System.Text;

namespace BankDataAccessLayer
{
    public class TransactionsData
    {
        public static DataTable GetAllTransactions()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = @"SELECT  T.TransactionDateTime AS [DateTime],
                                     T.TransactionType     AS [Type],
                                     S.AccountNumber       AS [Account],
                                     ISNULL(R.AccountNumber, '-')AS [To Account],
                                     T.Amount,
                                     T.BalanceAfter  AS [Balance After],
                                     ISNULL(CAST(T.ReceiverBalanceAfter AS varchar(50)),'-') AS [Rec Balance After],
                                     U.UserName
                            FROM TransactionsRecord T
                            INNER JOIN Users U   ON T.UserID = U.UserID
                            INNER JOIN Clients S ON T.Account = S.ClientID
                            LEFT JOIN Clients R  ON T.ToAccount = R.ClientID
                            ORDER BY T.TransactionDateTime DESC";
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
        public static bool Depsit(DateTime TransactionDateTime, string TransactionType, int Account, decimal Amount, int UserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = @"Declare @NewBalance Decimal(18,2);
                            UPDATE Clients
                            SET
                            Balance += @Amount
                            WHERE ClientID = @Account and IsActive = 1
                            IF @@ROWCOUNT = 0 RETURN;
                            Select @NewBalance =  Balance from Clients
                            where ClientID = @Account
                            INSERT INTO TransactionsRecord
                            (TransactionDateTime
                            ,TransactionType
                            ,Account
                            ,Amount
                            ,BalanceAfter
                            ,UserID)
                            VALUES
                            (@TransactionDateTime
                            ,@TransactionType
                            ,@Account
                            ,@Amount
                            ,@NewBalance
                            ,@UserID)";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TransactionDateTime", TransactionDateTime);
            command.Parameters.AddWithValue("@TransactionType", TransactionType);
            command.Parameters.AddWithValue("@Account", Account);
            command.Parameters.AddWithValue("@Amount", Amount);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                RowsAffected= command.ExecuteNonQuery();
                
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
            return RowsAffected > 0;
        }
        public static bool Withdraw(DateTime TransactionDateTime, string TransactionType, int Account, decimal Amount, int UserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = @"Declare @NewBalance Decimal(18,2);
                            UPDATE Clients
                            SET
                            Balance -= @Amount
                            WHERE ClientID = @Account and IsActive = 1 and Balance >= @Amount
                            IF @@ROWCOUNT = 0 RETURN;
                            Select @NewBalance =  Balance from Clients
                            where ClientID = @Account
                            INSERT INTO TransactionsRecord
                            (TransactionDateTime
                            ,TransactionType
                            ,Account
                            ,Amount
                            ,BalanceAfter
                            ,UserID)
                            VALUES
                            (@TransactionDateTime
                            ,@TransactionType
                            ,@Account
                            ,@Amount
                            ,@NewBalance
                            ,@UserID)";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TransactionDateTime", TransactionDateTime);
            command.Parameters.AddWithValue("@TransactionType", TransactionType);
            command.Parameters.AddWithValue("@Account", Account);
            command.Parameters.AddWithValue("@Amount", Amount);
            command.Parameters.AddWithValue("@UserID", UserID);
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
            return RowsAffected > 0;
        }
        public static bool Transfere(DateTime TransactionDateTime, string TransactionType, int Account,int ToAccount ,decimal Amount, int UserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string Query = @"Declare @SenderNewBalance Decimal(18,2);
                            Declare @RecieverNewBalance Decimal(18,2);    
                            UPDATE Clients
                            SET
                            Balance -= @Amount
                            WHERE ClientID = @Account and IsActive = 1 and Balance >= @Amount
                            IF @@ROWCOUNT = 0 RETURN;
                            UPDATE Clients
                            SET
                            Balance += @Amount
                            WHERE ClientID = @ToAccount and IsActive = 1
                            Select @SenderNewBalance =  Balance from Clients
                            where ClientID = @Account
                            Select @RecieverNewBalance =  Balance from Clients
                            where ClientID = @ToAccount
                            INSERT INTO TransactionsRecord
                            (TransactionDateTime
                            ,TransactionType
                            ,Account
                            ,ToAccount
                            ,Amount
                            ,BalanceAfter
                            ,ReceiverBalanceAfter
                            ,UserID)
                            VALUES
                            (@TransactionDateTime
                            ,@TransactionType
                            ,@Account
                            ,@ToAccount
                            ,@Amount
                            ,@SenderNewBalance
                            ,@RecieverNewBalance
                            ,@UserID)";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TransactionDateTime", TransactionDateTime);
            command.Parameters.AddWithValue("@TransactionType", TransactionType);
            command.Parameters.AddWithValue("@Account", Account);
            command.Parameters.AddWithValue("@ToAccount", ToAccount);
            command.Parameters.AddWithValue("@Amount", Amount);
            command.Parameters.AddWithValue("@UserID", UserID);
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
            return RowsAffected > 0;
        }
    }
}
