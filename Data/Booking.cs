using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Data
{
    public class Booking
    {
        #region Data Members
        private int noRooms;
        private string bookingID;
        private string checkIn;
        private string checkOut;
        private string bookingStatus;
        private bool paymentStatus;
        private double balanceRemaining;
        private List<string> roomsBooked;  // using List<string> as the "collection"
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

        public string CheckIn
        {
            get { return checkIn; }
            set { checkIn = value; }
        }

        public string CheckOut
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

        public List<string> RoomsBooked
        {
            get { return roomsBooked; }
            set { roomsBooked = value; }
        }
        #endregion

        #region Constructors
        public Booking()
        {
            noRooms = 0;
            bookingID = string.Empty;
            checkIn = string.Empty;
            checkOut = string.Empty;
            bookingStatus = string.Empty;
            paymentStatus = false;
            balanceRemaining = 0.0;
            roomsBooked = new List<string>();
        }

        public Booking(int noRooms, string bookingID, string checkIn, string checkOut,
                       string bookingStatus, bool paymentStatus, double balanceRemaining, List<string> roomsBooked)
        {
            this.noRooms = noRooms;
            this.bookingID = bookingID;
            this.checkIn = checkIn;
            this.checkOut = checkOut;
            this.bookingStatus = bookingStatus;
            this.paymentStatus = paymentStatus;
            this.balanceRemaining = balanceRemaining;
            this.roomsBooked = roomsBooked ?? new List<string>();
        }
        #endregion

        #region Methods
        public int GetNoRooms()
        {
            return noRooms;
        }

        public string GetBookingID()
        {
            return bookingID;
        }

        public string GetCheckIn()
        {
            return checkIn;
        }

        public string GetBookingStatus()
        {
            return bookingStatus;
        }

        public bool GetPaymentStatus()
        {
            return paymentStatus;
        }

        public List<string> GetRoomsBooked()
        {
            return roomsBooked;
        }
        #endregion

        #region ToString
        public override string ToString()
        {
            return $"Booking ID: {bookingID}\n" +
                   $"No. of Rooms: {noRooms}\n" +
                   $"Check-In: {checkIn}\n" +
                   $"Check-Out: {checkOut}\n" +
                   $"Status: {bookingStatus}\n" +
                   $"Payment Status: {(paymentStatus ? "Paid" : "Unpaid")}\n" +
                   $"Balance Remaining: {balanceRemaining:C}\n" +
                   $"Rooms Booked: {string.Join(", ", roomsBooked)}";
        }
        #endregion
    }
}
