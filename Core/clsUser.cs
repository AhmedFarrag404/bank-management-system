using System;
using System.Collections.Generic;
using System.IO;

namespace BankSystemWinForms.Core
{
    public class clsUser : clsPerson
    {
        public struct stLoginRegisterRecord
        {
            public string DateTime;
            public string UserName;
            public string Password;
            public int Permissions;
        }

        private enum enMode { EmptyMode = 0, UpdateMode = 1, AddNewMode = 2 }
        private enMode _Mode;
        private string _UserName;
        private string _Password;
        private int _Permissions;
        private bool _MarkedForDelete = false;

        private const string UsersFile = "Users.txt";
        private const string LoginRegisterFile = "LoginRegister.txt";
        private const string Sep = "#//#";

        [Flags]
        public enum enPermissions
        {
            eAll = -1, pListClients = 1, pAddNewClient = 2, pDeleteClient = 4,
            pUpdateClients = 8, pFindClient = 16, pTranactions = 32, pManageUsers = 64,
            pShowLogInRegister = 128, pCurrencyExchange = 256
        }

        public clsUser(string firstName, string lastName, string email, string phone,
            string userName, string password, int permissions)
            : this(enMode.UpdateMode, firstName, lastName, email, phone, userName, password, permissions) { }

        private clsUser(enMode mode, string firstName, string lastName, string email, string phone,
            string userName, string password, int permissions)
            : base(firstName, lastName, email, phone)
        {
            _Mode = mode; _UserName = userName; _Password = password; _Permissions = permissions;
        }

        public bool IsEmpty() => _Mode == enMode.EmptyMode;
        public bool MarkedForDeleted() => _MarkedForDelete;

        public string GetUserName() => _UserName;
        public void SetUserName(string v) { _UserName = v; }
        public void SetPassword(string v) { _Password = v; }
        public string GetPassword() => _Password;
        public void SetPermissions(int v) { _Permissions = v; }
        public int GetPermissions() => _Permissions;

        private static clsUser _ConvertLinetoUserObject(string line)
        {
            var v = clsString.Split(line, Sep);
            return new clsUser(enMode.UpdateMode, v[0], v[1], v[2], v[3], v[4], clsUtil.DecryptText(v[5]), int.Parse(v[6]));
        }

        private static string _ConvertUserObjectToLine(clsUser u)
        {
            return u.getFirstName() + Sep + u.getLastName() + Sep + u.getEmail() + Sep + u.getPhone() + Sep
                + u.GetUserName() + Sep + clsUtil.EncryptText(u.GetPassword()) + Sep + u.GetPermissions();
        }

        private static List<clsUser> _LoadUsersDataFromFile()
        {
            var list = new List<clsUser>();
            if (File.Exists(UsersFile))
                foreach (var line in File.ReadAllLines(UsersFile))
                    if (!string.IsNullOrEmpty(line)) list.Add(_ConvertLinetoUserObject(line));
            return list;
        }

        private static void _SaveUsersDataToFile(List<clsUser> users)
        {
            using var f = new StreamWriter(UsersFile, false);
            foreach (var u in users)
                if (!u.MarkedForDeleted()) f.WriteLine(_ConvertUserObjectToLine(u));
        }

        private void _Update()
        {
            var users = _LoadUsersDataFromFile();
            for (int i = 0; i < users.Count; i++)
                if (users[i].GetUserName() == _UserName) { users[i] = this; break; }
            _SaveUsersDataToFile(users);
        }

        private void _AddNew()
        {
            using var f = new StreamWriter(UsersFile, true);
            f.WriteLine(_ConvertUserObjectToLine(this));
        }

        public static clsUser Find(string userName)
        {
            if (File.Exists(UsersFile))
                foreach (var line in File.ReadAllLines(UsersFile))
                {
                    if (string.IsNullOrEmpty(line)) continue;
                    var u = _ConvertLinetoUserObject(line);
                    if (u.GetUserName() == userName) return u;
                }
            return _GetEmptyUserObject();
        }

        public static clsUser Find(string userName, string password)
        {
            if (File.Exists(UsersFile))
                foreach (var line in File.ReadAllLines(UsersFile))
                {
                    if (string.IsNullOrEmpty(line)) continue;
                    var u = _ConvertLinetoUserObject(line);
                    if (u.GetUserName() == userName && u.GetPassword() == password) return u;
                }
            return _GetEmptyUserObject();
        }

        private static clsUser _GetEmptyUserObject() => new clsUser(enMode.EmptyMode, "", "", "", "", "", "", 0);

        public enum enSaveResults { svFaildEmptyObject = 0, svSucceeded = 1, svFaildUserNameExists = 2 }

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
                    if (IsUserExist(_UserName)) return enSaveResults.svFaildUserNameExists;
                    _AddNew();
                    _Mode = enMode.UpdateMode;
                    return enSaveResults.svSucceeded;
            }
            return enSaveResults.svFaildEmptyObject;
        }

        public static bool IsUserExist(string userName) => !Find(userName).IsEmpty();

        public bool Delete()
        {
            var users = _LoadUsersDataFromFile();
            foreach (var u in users)
                if (u.GetUserName() == _UserName) { u._MarkedForDelete = true; break; }
            _SaveUsersDataToFile(users);

            setFirstName(""); setLastName(""); setEmail(""); setPhone("");
            _UserName = ""; _Password = ""; _Permissions = 0; _Mode = enMode.EmptyMode;
            return true;
        }

        public static clsUser GetAddNewUserObject(string userName) => new clsUser(enMode.AddNewMode, "", "", "", "", userName, "", 0);

        public static List<clsUser> GetUsersList() => _LoadUsersDataFromFile();

        public bool CheckAccessPermission(enPermissions permission)
        {
            if (_Permissions == (int)enPermissions.eAll) return true;
            return ((int)permission & _Permissions) == (int)permission;
        }

        public void RegisterLogIn()
        {
            string line = clsDate.GetSystemDateTimeString() + Sep + _UserName + Sep + clsUtil.EncryptText(_Password) + Sep + _Permissions;
            using var f = new StreamWriter(LoginRegisterFile, true);
            f.WriteLine(line);
        }

        public static List<stLoginRegisterRecord> GetLoginRegisterList()
        {
            var list = new List<stLoginRegisterRecord>();
            if (File.Exists(LoginRegisterFile))
                foreach (var line in File.ReadAllLines(LoginRegisterFile))
                {
                    if (string.IsNullOrEmpty(line)) continue;
                    var v = clsString.Split(line, Sep);
                    list.Add(new stLoginRegisterRecord
                    {
                        DateTime = v[0],
                        UserName = v[1],
                        Password = clsUtil.DecryptText(v[2]),
                        Permissions = int.Parse(v[3])
                    });
                }
            return list;
        }
    }
}
