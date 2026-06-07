using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace WindowsFormsApp1
{
    internal class Store
    {
        DBConnection db;


        public Store()
        {
            db = new DBConnection();
        }

        public DataTable AddItem(Item item)
        {
            return db.AddItemToDB(item);
        }

        public DataTable DeleteItem(int code)
        {
            return db.DeleteItemFromDB(code);
        }

        public DataTable ReadItemsTable()
        {
            return db.ReadItemsTable();
        }
    }
}
