namespace BankSystemWinForms.Core
{
    public class clsPerson
    {
        private string _FirstName;
        private string _LastName;
        private string _Email;
        private string _Phone;

        public clsPerson(string firstName, string lastName, string email, string phone)
        {
            _FirstName = firstName;
            _LastName = lastName;
            _Email = email;
            _Phone = phone;
        }

        public void setFirstName(string v) { _FirstName = v; }
        public string getFirstName() => _FirstName;

        public void setLastName(string v) { _LastName = v; }
        public string getLastName() => _LastName;

        public void setEmail(string v) { _Email = v; }
        public string getEmail() => _Email;

        public void setPhone(string v) { _Phone = v; }
        public string getPhone() => _Phone;

        public string FullName() => _FirstName + " " + _LastName;
    }
}
