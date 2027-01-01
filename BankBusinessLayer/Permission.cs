using System;
using System.Collections.Generic;
using System.Text;

namespace BankBusinessLayer
{
    [Flags]
    public enum enPermissions
    {
        None = 0,
        ListClients = 1,
        AddNewClient = 2,
        DeleteClient = 4,
        UpdateClient = 8,
        Transactions = 16,
        ManageUsers = 32,
        ShowLoginRegister = 64,
        CurrencyExchange = 128,
        All = -1
    }
}
