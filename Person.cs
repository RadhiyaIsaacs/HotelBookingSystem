using System;

namespace HotelBookingSystem
{
    public abstract class Person
    {
        // Abstract base class with ID, Name, and Phone.
        // Includes default and parameterized constructors and a ToString method.
        #region Data Members
        private int id;
        private string name;
        private string telephone;
        #endregion

        #region Properties
        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Telephone
        {
            get { return telephone; }
            set { telephone = value; }
        }
        #endregion

        #region Constructors
        public Person()
        {
            id = 0;
            name = string.Empty;
            telephone = string.Empty;
        }

        public Person(int pID, string pName, string pTelephone)
        {
            id = pID;
            name = pName;
            telephone = pTelephone;
        }
        #endregion

        #region ToString Method
        public override string ToString()
        {
            return $"ID: {ID}\nName: {Name}\nTelephone: {Telephone}";
        }
        #endregion
    }
}
