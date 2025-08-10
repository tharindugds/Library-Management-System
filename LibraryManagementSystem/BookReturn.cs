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
using System.Xml.Linq;

namespace LibraryManagementSystem
{
    public partial class BookReturn : Form
    {
        string bookTitle;
        string bookIssueDate;
        int rowId;
        public BookReturn()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            if (txtMemberID.Text != string.Empty)
            {
                String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                using (SqlConnection con = new SqlConnection(CS))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = " select *from tblBookLending where memberID ='" + int.Parse(txtMemberID.Text) + "' and returnDate is null";
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet dataSet = new DataSet();
                    da.Fill(dataSet);

                    if (dataSet.Tables[0].Rows.Count != 0)
                    {
                        dataGridView1.DataSource = dataSet.Tables[0];
                    }
                    else
                    {
                        MessageBox.Show("Student Number is invalid or no book issued", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                rowId = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                bookTitle = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                bookIssueDate = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            }
            txtBookTitle.Text = bookTitle;
            txtIssueDate.Text = bookIssueDate;
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                con.Open();
                cmd.CommandText = "Update tblBookLending set returnDate='" + txtReturnDate.Value.Date + "' where memberID ='" + int.Parse(txtMemberID.Text) + "' and ID =" + rowId + " ";
                cmd.ExecuteNonQuery();
                MessageBox.Show(bookTitle + " Book is returned Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.ClearSelection();
                txtMemberID.Clear();
                txtBookTitle.Clear();
                txtIssueDate.Clear();   

            }
        }
    }
}
