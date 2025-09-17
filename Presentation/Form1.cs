using HotelBookingSystem.Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static HotelBookingSystem.Form1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HotelBookingSystem
{
    public partial class Form1 : Form
    {
        #region Variables 
        protected FormState state;
        Guest guest;
        private GuestController guestController = new GuestController();

        #endregion

        public enum FormState
        {
            View = 0,
            New_Booking = 1,
            View_Bookings = 2,
            Report = 3,
            View_Guest = 4,
            searchGuest =5,
            add_guest = 6
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HideAllGuestControls();
            // Configure ListView
            guestList.View = View.Details;
            guestList.FullRowSelect = true; // optional: selects entire row
            guestList.GridLines = true;     // optional: show grid lines

            // Define columns
            guestList.Columns.Clear();
            guestList.Columns.Add("Guest ID", 100);
            guestList.Columns.Add("Name", 150);
            guestList.Columns.Add("Address", 200);
            guestList.Columns.Add("Phone", 100);
            guestList.Columns.Add("Email", 150);
        }

        private void PopulateGuestList(IEnumerable<Guest> guests)
        {
            guestList.Items.Clear();
            guestList.Visible = true;

            foreach (var g in guests)
            {
                ListViewItem item = new ListViewItem(g.GuestId);
                item.SubItems.Add(g.Name);
                item.SubItems.Add(g.Address);
                item.SubItems.Add(g.Phone);
                item.SubItems.Add(g.Email);

                guestList.Items.Add(item);
            }
        }



        private void ShowGuestForm()
        {
            // Show guest input fields
            idLabel.Visible = true;
            idTxtBox.Visible = true;
            nameLabel.Visible = true;
            nameTxtBox.Visible = true;
            addLabel.Visible = true;
            addTxtBox.Visible = true;
            phoneTxtBox.Visible = true;
            PhoneLabel.Visible = true;
            emailLabel.Visible = true;
            emailTxtBox.Visible = true;

            // Hide search controls (if you have them)
            guestIdLabel.Visible = false;
            guestIdTxtBox.Visible = false;
            searchBtn.Visible = false;
            searchGuest.Visible = false;
            newGuestButton.Visible = false;
        }

        private void ShowSearchForm()
        {
            // Hide guest input fields
            idLabel.Visible = true;
            idTxtBox.Visible = true;
            nameLabel.Visible = true;
            nameTxtBox.Visible = true;
            addLabel.Visible = true;
            addTxtBox.Visible = true;
            phoneTxtBox.Visible = true;
            PhoneLabel.Visible = true;
            emailLabel.Visible = true;
            emailTxtBox.Visible = true;

            // Show search controls
            guestIdLabel.Visible = true;
            guestIdTxtBox.Visible = true;
            searchBtn.Visible = false;
            newGuestButton.Visible = false;
            searchGuest.Visible = true;
        }

        private void HideAllGuestControls()
        {
            // Guest details
            idLabel.Visible = false;
            idTxtBox.Visible = false;
            nameLabel.Visible = false;
            nameTxtBox.Visible = false;
            addLabel.Visible = false;
            addTxtBox.Visible = false;
            phoneTxtBox.Visible = false;
            PhoneLabel.Visible = false;
            emailLabel.Visible = false;
            emailTxtBox.Visible = false;
            guestList.Visible = false;
            // Search
            guestIdLabel.Visible = false;
            guestIdTxtBox.Visible = false;
            searchBtn.Visible = true;
            newGuestButton.Visible = true;
        }






        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            state = FormState.searchGuest;

        }
        private void PopulateGuestDetails(Guest guest)
        {
            if (guest == null)
            {
                MessageBox.Show("Guest not found.");
                return;
            }

            // Populate text boxes
            idTxtBox.Text = guest.GuestId;
            nameTxtBox.Text = guest.Name;
            addTxtBox.Text = guest.Address;
            phoneTxtBox.Text = guest.Phone;
            emailTxtBox.Text = guest.Email;

            // Populate ListView for a single guest
            guestList.Items.Clear();
            guestList.Visible = true;

            ListViewItem item = new ListViewItem(guest.GuestId);
            item.SubItems.Add(guest.Name);
            item.SubItems.Add(guest.Address);
            item.SubItems.Add(guest.Phone);
            item.SubItems.Add(guest.Email);

            guestList.Items.Add(item);
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            state = FormState.searchGuest;
            ShowSearchForm();

            
        }


        private void GuestTab_Click(object sender, EventArgs e)
        {
           
        }

        private void newGuestButton_Click(object sender, EventArgs e)
        {
            state = FormState.add_guest;
            ShowGuestForm();
        }

        private void guestCancel_Click(object sender, EventArgs e)
        {
            HideAllGuestControls();
            // Reset guest input fields
            idTxtBox.Text = string.Empty;
            nameTxtBox.Text = string.Empty;
            addTxtBox.Text = string.Empty;
            phoneTxtBox.Text = string.Empty;
            emailTxtBox.Text = string.Empty;

            // Reset search fields
            guestIdTxtBox.Text = string.Empty;
        }

        private void searchGuest_Click(object sender, EventArgs e)
        {
            //var allGuests = guestController.GetAllGuests();
            //PopulateGuestList(allGuests);


            string searchText = guestIdTxtBox.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Please enter a valid Guest ID.");
                return;
            }

            Guest guest = guestController.GetGuestById(searchText); // assuming GuestId is string
            if (guest != null)
            {
                PopulateGuestDetails(guest);  // fills both textboxes and ListView
            }
            else
            {
                MessageBox.Show("Guest not found.");
                guestList.Items.Clear();
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(nameTxtBox.Text))
                {
                    MessageBox.Show("Please enter the Name.");
                    return;
                }

                // Auto-generate GuestId
                string newGuestId = guestController.GenerateNextGuestId();

                // Create Guest object from form inputs
                Guest newGuest = new Guest
                {
                    GuestId = newGuestId,
                    Name = nameTxtBox.Text.Trim(),
                    Address = addTxtBox.Text.Trim(),
                    Phone = phoneTxtBox.Text.Trim(),
                    Email = emailTxtBox.Text.Trim()
                };

                // Call controller to add to database
                guestController.AddGuest(newGuest);

                MessageBox.Show($"Guest saved successfully! Assigned Guest ID: {newGuestId}");

                // Reset form
                guestCancel_Click(sender, e);

                // Refresh ListView with all guests
                var allGuests = guestController.GetAllGuests();
                PopulateGuestList(allGuests);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving guest: " + ex.Message);
            }
        }


    }
}
