namespace BankBusinessLayer
{
    public class clsPerson
    {
        protected enum enMode { AddNew = 0, Update = 1 };
        protected enMode Mode = enMode.AddNew;
        public int ID { get; set; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public string FullName()
        {
            return FirstName + " " + LastName;
        }
    }
}
