using HotelBookingSystem.Buisness;
using HotelBookingSystem.Properties;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HotelBookingSystem.Data
{
    public class GuestDB : DB
    {
        public Guest GetGuestById(string id)
        {
            using (cnMain = new SqlConnection(strConn))
            {
                string sql = "SELECT GuestId, Name, Address, Phone, Email FROM Guests WHERE GuestId = @GuestId";
                SqlCommand cmd = new SqlCommand(sql, cnMain);
                cmd.Parameters.AddWithValue("@GuestId", id);

                cnMain.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Guest
                        {
                            GuestId = (string)reader["GuestId"],
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Email = reader["Email"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public List<Guest> GetAllGuests()
        {
            var guests = new List<Guest>();
            using (cnMain = new SqlConnection(strConn))
            {
                string sql = "SELECT GuestId, Name, Address, Phone, Email FROM Guests";
                SqlCommand cmd = new SqlCommand(sql, cnMain);

                cnMain.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        guests.Add(new Guest
                        {
                            GuestId = reader["GuestId"].ToString(),
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Email = reader["Email"].ToString()
                        });
                    }
                }
            }
            return guests;
        }

        public void AddGuest(Guest guest)
        {
            using (SqlConnection conn = new SqlConnection(Settings.Default.BookingsConnectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Guests (GuestId,Id, Name, Address, Phone, Email)
                       VALUES (@GuestId,@Id, @Name, @Address, @Phone, @Email)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@GuestId", guest.GuestId);
                    cmd.Parameters.AddWithValue("@Id", guest.GuestId);
                    cmd.Parameters.AddWithValue("@Name", guest.Name);
                    cmd.Parameters.AddWithValue("@Address", guest.Address);
                    cmd.Parameters.AddWithValue("@Phone", guest.Phone);
                    cmd.Parameters.AddWithValue("@Email", guest.Email);

                    cmd.ExecuteNonQuery();
                }
            }
        }

    
}
}
