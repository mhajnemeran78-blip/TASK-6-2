using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class DBConnection
    {
        string strCon = @"Data Source=Miran\SQLEXPRESS;Initial Catalog=StoreDB;Integrated Security=True;TrustServerCertificate=True";
        SqlConnection con;
        SqlDataAdapter da;
        DataTable dt;
        SqlCommand cmd;

        public DBConnection()
        {
            con = new SqlConnection(strCon);
        }
        public DataTable ReadItemsTable()
        {
            dt = new DataTable();

            string sql = "SELECT * FROM TBItem";

            da = new SqlDataAdapter(sql, con);

            da.Fill(dt);

            return dt;
        }
        public DataTable AddItemToDB(Item item)
        {
            con.Open();

            string sql = $"INSERT INTO TBItem(Name,Description,Price) " +
                         $"VALUES('{item.Name}','{item.Description}',{item.Price})";

            cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();

            return ReadItemsTable();
        }
        public DataTable DeleteItemFromDB(int code)
        {
            con.Open();

            string sql = $"DELETE FROM TBItem WHERE Code={code}";

            cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();

            return ReadItemsTable();
        }
    }
}
