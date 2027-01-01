using BankManagementSystem_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BankBusinessLayer
{
    public class clsClient : clsPerson
    {
        public string AccountNumber { get; set; }
        public string PinCode { get; set; }
        public decimal Balance { get; set; }
        public clsClient()
        {
            this.ID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Email = "";
            this.Phone = "";
            this.AccountNumber = "";
            this.PinCode = "";
            this.Balance = 0;
            Mode = enMode.AddNew;
        }
        private clsClient(string AccountNumber,int ClientID,string FirstName, string LastName, string Email, string Phone,
            string PinCode, decimal Balance)
        {
            this.ID= ClientID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Phone = Phone;
            this.AccountNumber = AccountNumber;
            this.PinCode = PinCode;
            this.Balance = Balance;
            Mode = enMode.Update;
        }
        public static clsClient Find(string AccountNumber)
        {
            int ClientID = 0; string FirstName = "", LastName = "", Email = "", Phone = "", PinCode = "";
            decimal Balance = 0;

            if (clsClientsDataAccess.GetClientByAccountNumber(AccountNumber, ref ClientID,ref FirstName, ref LastName,
                        ref Email, ref Phone, ref PinCode, ref Balance))
                return new clsClient(AccountNumber, ClientID, FirstName, LastName, Email, Phone, PinCode, Balance);
            else
                return null;
        }
        private bool _AddNewClient()
        {
            this.ID = clsClientsDataAccess.AddNewClient(this.AccountNumber, this.FirstName, this.LastName, this.Email, this.Phone, this.PinCode,
                this.Balance);
            return this.ID != -1;
        }
        private bool _UpdateClient()
        {
            return clsClientsDataAccess.UpdateClient(this.AccountNumber, this.FirstName, this.LastName, this.Email, this.Phone, this.PinCode);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewClient())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:

                    return _UpdateClient();
            }
            return false;

        }
        public static bool DeleteClient(string AccountNumber)
        {
            return clsClientsDataAccess.DeleteClient(AccountNumber);
        }
        private static DataTable _AddFullName(DataTable dt)
        {
            if (dt.Columns.Contains("FirstName"))
                dt.Columns.Add("FullName", typeof(string), "FirstName + ' ' + LastName");
            return dt;
        }
        public static DataTable GetAllClients()
        {
            return _AddFullName(clsClientsDataAccess.GetAllClients());
        }
        public static bool IsClientExist(string AccountNumber)
        {
            return clsClientsDataAccess.IsClientExist(AccountNumber);
        }
    }
}
