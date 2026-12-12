using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace BankSystemWinForms.Core
{
    public class clsBankClient : clsPerson
    {
        public struct stTransactionsLogRecord
        {
            public string DateTime;
            public string TransactionType;
            public string SourceAccountNumber;
            public string DestinationAccountNumber;
            public double Amount;
            public double SourceBalanceAfter;
            public double DestinationBalanceAfter;
            public string UserName;
        }

        private enum enMode { EmptyMode = 0, UpdateMode = 1, AddNewMode = 2 }
        private enMode _Mode;
        private string _AccountNumber;
        private string _PinCode;
        private double _AccountBalance;
        private bool _MarkedForDelete = false;

        private const string ClientsFile = "Clients Record.txt";
        private const string TransactionsLogFile = "TransactionsLog.txt";
        private const string Sep = "#//#";

        public clsBankClient(string firstName, string lastName, string email, string phone,
            string accountNumber, string pinCode, double accountBalance)
            : this(enMode.UpdateMode, firstName, lastName, email, phone, accountNumber, pinCode, accountBalance) { }

        private clsBankClient(enMode mode, string firstName, string lastName, string email, string phone,
            string accountNumber, string pinCode, double accountBalance)
            : base(firstName, lastName, email, phone)
        {
            _Mode = mode; _AccountNumber = accountNumber; _PinCode = pinCode; _AccountBalance = accountBalance;
        }

        public bool IsEmpty() => _Mode == enMode.EmptyMode;
        public string AccountNumber() => _AccountNumber;
        public void setPinCode(string v) { _PinCode = v; }
        public string GetPinCode() => _PinCode;
        public void setAccountBalance(double v) { _AccountBalance = v; }
        public double GetAccountBalance() => _AccountBalance;
        public bool MarkedForDeleted() => _MarkedForDelete;

        private static clsBankClient _ConvertLineToClientObject(string line)
        {
            var v = clsString.Split(line, Sep);
            return new clsBankClient(enMode.UpdateMode, v[0], v[1], v[2], v[3], v[4], v[5],
                double.Parse(v[6], CultureInfo.InvariantCulture));
        }

        private static string _ConvertClientObjectToLine(clsBankClient c)
        {
            return c.getFirstName() + Sep + c.getLastName() + Sep + c.getEmail() + Sep + c.getPhone() + Sep
                + c.AccountNumber() + Sep + clsUtil.EncryptText(c.GetPinCode()) + Sep
                + c.GetAccountBalance().ToString(CultureInfo.InvariantCulture);
        }

        private static List<clsBankClient> _LoadClientDataFromFile()
        {
            var list = new List<clsBankClient>();
            if (File.Exists(ClientsFile))
                foreach (var line in File.ReadAllLines(ClientsFile))
                    if (!string.IsNullOrEmpty(line)) list.Add(_ConvertLineToClientObject(line));
            return list;
        }

        private static void _SaveClientsDataToFile(List<clsBankClient> clients)
        {
            using var f = new StreamWriter(ClientsFile, false);
            foreach (var c in clients)
                if (!c.MarkedForDeleted()) f.WriteLine(_ConvertClientObjectToLine(c));
        }

        private void _Update()
        {
            var clients = _LoadClientDataFromFile();
            for (int i = 0; i < clients.Count; i++)
                if (clients[i].AccountNumber() == AccountNumber()) { clients[i] = this; break; }
            _SaveClientsDataToFile(clients);
        }

        private void _AddNew()
        {
            using var f = new StreamWriter(ClientsFile, true);
            f.WriteLine(_ConvertClientObjectToLine(this));
        }

        private static clsBankClient _GetEmptyClientObject() => new clsBankClient(enMode.EmptyMode, "", "", "", "", "", "", 0);

        public static clsBankClient Find(string accountNumber)
        {
            if (File.Exists(ClientsFile))
                foreach (var line in File.ReadAllLines(ClientsFile))
                {
                    if (string.IsNullOrEmpty(line)) continue;
                    var c = _ConvertLineToClientObject(line);
                    if (c.AccountNumber() == accountNumber) return c;
                }
            return _GetEmptyClientObject();
        }

        public enum enSaveResults { svFaildEmptyObject = 0, svSucceeded = 1, svFaildAccountNumberExists = 2 }

        public enSaveResults Save()
        {
            switch (_Mode)
            {
                case enMode.EmptyMode:
                    return enSaveResults.svFaildEmptyObject;
                case enMode.UpdateMode:
                    _Update();
                    return enSaveResults.svSucceeded;
                case enMode.AddNewMode:
                    if (IsClientExist(_AccountNumber)) return enSaveResults.svFaildAccountNumberExists;
                    _AddNew();
                    _Mode = enMode.UpdateMode;
                    return enSaveResults.svSucceeded;
            }
            return enSaveResults.svFaildEmptyObject;
        }

        public static bool IsClientExist(string accountNumber) => !Find(accountNumber).IsEmpty();

        public bool Delete()
        {
            var clients = _LoadClientDataFromFile();
            foreach (var c in clients)
                if (c.AccountNumber() == _AccountNumber) { c._MarkedForDelete = true; break; }
            _SaveClientsDataToFile(clients);

            setFirstName(""); setLastName(""); setEmail(""); setPhone("");
            _AccountNumber = ""; _PinCode = ""; _AccountBalance = 0; _Mode = enMode.EmptyMode;
            return true;
        }

        public static clsBankClient GetAddNewClientObject(string accountNumber) =>
            new clsBankClient(enMode.AddNewMode, "", "", "", "", accountNumber, "", 0);

        public static List<clsBankClient> GetClientsList() => _LoadClientDataFromFile();

        public void Deposit(double amount) { _AccountBalance += amount; Save(); }

        public bool Withdraw(double amount)
        {
            if (amount > _AccountBalance) return false;
            _AccountBalance -= amount;
            Save();
            return true;
        }

        public static double GetTotalBalances()
        {
            double total = 0;
            foreach (var c in _LoadClientDataFromFile()) total += c.GetAccountBalance();
            return total;
        }

        public bool Transfer(double amount, clsBankClient destination, string userName)
        {
            if (amount > _AccountBalance) return false;
            Withdraw(amount);
            destination.Deposit(amount);
            _RegisterTransferLog(amount, destination, userName);
            return true;
        }

        private void _RegisterTransferLog(double amount, clsBankClient destination, string userName)
        {
            string line = clsDate.GetSystemDateTimeString() + Sep + "Transfer" + Sep + AccountNumber() + Sep
                + destination.AccountNumber() + Sep + amount.ToString(CultureInfo.InvariantCulture) + Sep
                + GetAccountBalance().ToString(CultureInfo.InvariantCulture) + Sep
                + destination.GetAccountBalance().ToString(CultureInfo.InvariantCulture) + Sep + userName;
            using var f = new StreamWriter(TransactionsLogFile, true);
            f.WriteLine(line);
        }

        public void RegisterTransactionsLog(double amount, string userName, string transactionType)
        {
            string line = clsDate.GetSystemDateTimeString() + Sep + transactionType + Sep + AccountNumber() + Sep
                + "----" + Sep + amount.ToString(CultureInfo.InvariantCulture) + Sep
                + GetAccountBalance().ToString(CultureInfo.InvariantCulture) + Sep + "----" + Sep + userName;
            using var f = new StreamWriter(TransactionsLogFile, true);
            f.WriteLine(line);
        }

        private static stTransactionsLogRecord _ConvertTransactionsLogLineToRecord(string line)
        {
            var rec = new stTransactionsLogRecord { DestinationAccountNumber = "-", DestinationBalanceAfter = -1 };
            var v = clsString.Split(line, Sep);
            rec.DateTime = v[0];
            rec.TransactionType = v[1];
            rec.SourceAccountNumber = v[2];
            if (rec.TransactionType == "Transfer") rec.DestinationAccountNumber = v[3];
            rec.Amount = double.Parse(v[4], CultureInfo.InvariantCulture);
            rec.SourceBalanceAfter = double.Parse(v[5], CultureInfo.InvariantCulture);
            if (rec.TransactionType == "Transfer") rec.DestinationBalanceAfter = double.Parse(v[6], CultureInfo.InvariantCulture);
            rec.UserName = v[7];
            return rec;
        }

        public static List<stTransactionsLogRecord> GetTransactionsLogList()
        {
            var list = new List<stTransactionsLogRecord>();
            if (File.Exists(TransactionsLogFile))
                foreach (var line in File.ReadAllLines(TransactionsLogFile))
                    if (!string.IsNullOrEmpty(line)) list.Add(_ConvertTransactionsLogLineToRecord(line));
            return list;
        }
    }
}
