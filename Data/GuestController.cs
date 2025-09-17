using HotelBookingSystem.Buisness;
using HotelBookingSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;

public class GuestController
{
    private GuestDB guestDb = new GuestDB();

    public Guest GetGuestById(string id)
    {
        // Add any business rules here if needed
        return guestDb.GetGuestById(id);
    }

    public List<Guest> GetAllGuests()
    {
        return guestDb.GetAllGuests();
    }

    public void AddGuest(Guest guest)
    {
        // Validate guest
        if (string.IsNullOrEmpty(guest.Name))
            throw new ArgumentException("Name is required");

        guestDb.AddGuest(guest);
    }

    public string GenerateNextGuestId()
    {
        var allGuests = guestDb.GetAllGuests();
        if (allGuests.Count == 0)
            return "GUEST001";

        // Get the last numeric part
        int maxId = allGuests
            .Select(g => int.Parse(g.GuestId.Replace("GUEST", "")))
            .Max();

        int nextId = maxId + 1;
        return $"GUEST{nextId:D3}"; // D3 = pad with 3 digits
    }

}
