using HotelBookingSystem.Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelBookingSystem
{
    public partial class Form1 : Form
    {
        Booking booking;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void PopulateObject()
        {
            booking.NoRooms = comboBox1.SelectedItem.ToString();
            booking.CheckIn =  /// i googled and theres this thing where u can choose a range of dates or u can just select 1 ... what are we doing ?
            // get the rooms 
            // 
        }
        public void setUpRoomListView()
        {
            listView1.Clear();
            ListView.Columns.Insert(0, "RoomID", 120, HorizontalAlignment.Left);
            // what else can we show ?
            // need to loop through the available rooms and add it to the view :  foreach (Employee employee in employees)
            {
                //employeeDetails = new ListViewItem();
                //employeeDetails.Text = employee.ID.ToString();
            //    employeeDetails.SubItems.Add(employee.EmployeeID.ToString());
            // then i the activated method we call setup
            // how are we choosing the rooms?
            //
            } // check boxs next to available rooms and limit the number of checks they can do to the number of rooms they ask for
    }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
