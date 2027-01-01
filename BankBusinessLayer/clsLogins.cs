using BankDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BankBusinessLayer
{
    public class clsLogins
    {
        public static DataTable GetAllLogins()
        {
            return LoginsData.GetAllLogins();
        }
        public static void Registerlog(int UserID,int Permissions)
        {
            LoginsData.RegisterLogin(UserID,Permissions);
        }
    }
}
