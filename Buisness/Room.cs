using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem.Buisness
{
    public class Room
    {
        #region data members
        private string roomId;
        private bool status;
        #endregion

        #region property members
        public string RoomID
        {
            get { return roomId; }
            set { roomId = value; }
        }
        public bool Status
        {
            get { return status; }
            set { status = value; }
        }
        #endregion

        public Room(string Rnumber)
        {
            roomId = Rnumber;
            status = true;
        }

    }
}
