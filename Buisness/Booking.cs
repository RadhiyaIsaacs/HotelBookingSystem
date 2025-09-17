using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Xml.Schema;

namespace HotelBookingSystem.Buisness
{
    internal class Booking
    {
        #region Data Members
        private int noRooms;
        private string bookingID;
        private DateTime checkIn;
        private DateTime checkOut;
        private string bookingStatus;
        private bool paymentStatus;
        private double balanceRemaining;
        private Collection<Room> roomsBooked;  // using List<string> as the "collection"
        private double deposit;
        private double totalAmount;
        #endregion
        #region Properties
        public int NoRooms
        {
            get { return noRooms; }
            set { noRooms = value; }
        }

        public string BookingID
        {
            get { return bookingID; }
            set { bookingID = value; }
        }

        public DateTime CheckIn
        {
            get { return checkIn; }
            set { checkIn = value; }
        }

        public DateTime CheckOut
        {
            get { return checkOut; }
            set { checkOut = value; }
        }

        public string BookingStatus
        {
            get { return bookingStatus; }
            set { bookingStatus = value; }
        }

        public bool PaymentStatus
        {
            get { return paymentStatus; }
            set { paymentStatus = value; }
        }

        public double BalanceRemaining
        {
            get { return balanceRemaining; }
            set { balanceRemaining = value; }
        }

        public Collection<Room> RoomsBooked
        {
            get { return roomsBooked; }
            set { roomsBooked = value; }
        }
        public double Deposit
        {
            get { return deposit; }
            set { deposit = value; }
        }
        public double TotalAmount
        {
            get { return totalAmount; }
            set { totalAmount = value; }
        }
        #endregion
        #region constructor
        public Booking(int rooms, string bid, DateTime checkin, DateTime checkout, string status, bool payment, double bal, Collection<Room> roomsBooked)
        {
            noRooms = rooms;
            bookingID = bid;
            checkIn = checkin;
            checkOut = checkout;
            bookingStatus = status;
            paymentStatus = payment;
            balanceRemaining = bal;
            this.roomsBooked = roomsBooked;
        }
        #endregion
        
        public void perNight(DateTime d)
        {
            //check season * by num rooms = total 
            // * 10%  = deposit 
        }
    }
}
