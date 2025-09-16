using HotelBookingSystem.Properties;//***needs to be added to be able to use the Settings property
using System;
using System.Collections.Generic;
//Name Spaces
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelBookingSystem.Data
{
    public class DB
    {
        #region Variables
        protected  string strConn = Settings.Default.BookingsConnectionString;
        protected SqlConnection cnMain;
        protected DataSet dsMain;
        protected SqlDataAdapter daMain;
        #endregion

    }
}