using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabExam
{
    public class DbCon
    {
        private SqlConnection Con;
        public DbCon()
        {
            string ConnectionString = "Data Source=DESKTOP-1AD4B3I;Initial Catalog=LabExam;Integrated Security=True;TrustServerCertificate=True";
            Con = new SqlConnection(ConnectionString);
        }
        public bool UDI(string Qry)
        {
            
            Con.Open();
            SqlCommand Cmd = new SqlCommand(Qry, Con);
            bool res=Cmd.ExecuteNonQuery()>0;
            Con.Close();
            return res;
        }
        public DataTable Search(string Qry)
        {
            Con.Open();
            SqlCommand Cmd = new SqlCommand(Qry, Con);
            SqlDataAdapter sda = new SqlDataAdapter(Cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            Con.Close();
            return dt;
        }    
    }
}
