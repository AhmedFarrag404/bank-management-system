using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Transactions;


namespace BankBusinessLayer
{
    public class clsTransaction
    {
        public DateTime TranactionDateTime {  get; set; }
        public string TransactionType { get; set; }
        public int ClientID {  get; set; }
        public int ToClientID { get; set; }
        public decimal Amount { get; set; }
        public int UserID { get; set; }
        public clsTransaction()
        {
            this.TranactionDateTime = DateTime.Now;
            this.TransactionType = "";
            this.ClientID = 0;
            this.ToClientID = 0;
            this.Amount = 0;
            this.UserID = 0;
        }
        private clsTransaction(DateTime TransactionDateTime ,string TransactionType ,int ClientID, int ToClientID, decimal Amount ,int UserID)
        {
            this.TranactionDateTime = TransactionDateTime;
            this.TransactionType = TransactionType;
            this.ClientID = ClientID;
            this.ToClientID = ToClientID;
            this.Amount = Amount;
            this.UserID = UserID;
        }
        public bool Deposit()
        {
            return TransactionsData.Depsit(this.TranactionDateTime,this.TransactionType,this.ClientID, this.Amount,this.UserID);
        }
        public bool Withdraw()
        {
            return TransactionsData.Withdraw(this.TranactionDateTime, this.TransactionType, this.ClientID, this.Amount, this.UserID);
        }
        public bool Transfere()
        {
            return TransactionsData.Transfere(this.TranactionDateTime, this.TransactionType, this.ClientID,this.ToClientID,this.Amount, this.UserID);
        }
        public static DataTable GettAllTransactions()
        {
            return TransactionsData.GetAllTransactions();
        }
    }
}
