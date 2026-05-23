using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabExam
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnInsert_Click(object sender, EventArgs e)
        {
            
            string Qry = "INSERT INTO LBMS  VALUES ('"+ TxtBooksIsbnNum.Text + "', '"+ TxtBookTitle.Text + "', '"+ TxtAuthorName.Text + "', '"+ TxtPublicationYear.Text + "')";


            if (new DbCon().UDI(Qry))
            {
                MessageBox.Show("Book Inserted Successfully");
            }
            else
            {
                MessageBox.Show("Failed to Insert Book");
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string Qry = "SELECT * FROM LBMS WHERE bookIsbnsnum='" + TxtBooksIsbnNum.Text + "'";
            DataTable dt = new DbCon().Search(Qry);
           
            if (dt.Rows.Count > 0)
            {
                TxtBookTitle.Text = dt.Rows[0]["booktitle"].ToString();
                TxtAuthorName.Text = dt.Rows[0]["authorname"].ToString();
                TxtPublicationYear.Text = dt.Rows[0]["publicationyear"].ToString();
                //TxtAvailabilityStatus.Text = dt.Rows[0][].ToString();
              TxtAvailabilityStatus.Text = "Available";

                
            }
            else
            {
                MessageBox.Show("No Book Found");
            }
        }
    }
}
