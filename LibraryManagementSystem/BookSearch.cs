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

namespace LibraryManagementSystem
{
    public partial class BookSearch : Form
    {
        public BookSearch()
        {
            InitializeComponent();
        }

        private void BookSearch_Load(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {

                SqlCommand cmd = new SqlCommand("select bookTitle as BookName, bookAuthor as BookAuthor, bookPublisher as BookPublication, bookPurchasedDate as BookDate from tblBookInfo", con);
                con.Open();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataSet dataset = new DataSet();
                dataAdapter.Fill(dataset);
                dataGridView1.DataSource = dataset.Tables[0];
            }
        }

        private void txtSearchButton_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text != "")
            {
                String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                using (SqlConnection con = new SqlConnection(CS))
                {

                    SqlCommand cmd = new SqlCommand("select  bookTitle as BookName, bookAuthor as BookAuthor, bookPublisher as BookPublication, bookPurchasedDate as BookDate from tblBookInfo where bookTitle like '" + txtSearch.Text + "%'", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    dataGridView1.DataSource = dataset.Tables[0];
                }
            }
            else
            {
                String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                using (SqlConnection con = new SqlConnection(CS))
                {

                    SqlCommand cmd = new SqlCommand("select  bookTitle as BookName, bookAuthor as BookAuthor,  bookPublisher as BookPublication, bookPurchasedDate as BookDate from tblBookInfo", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    dataGridView1.DataSource = dataset.Tables[0];
                }
            }
        }
    }
}
