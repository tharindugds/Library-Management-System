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
    public partial class BookUpdate : Form
    {
        int bkId;
        int rowId;
        public BookUpdate()
        {
            InitializeComponent();
        }

        private void BookUpdate_Load(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {

                SqlCommand cmd = new SqlCommand("select *from tblBookInfo", con);
                con.Open();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataSet dataset = new DataSet();
                dataAdapter.Fill(dataset);
                dataGridView1.DataSource = dataset.Tables[0];
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].Cells[0].Value != null)
            {
                bkId = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            }
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand cmd = new SqlCommand("select *from tblBookInfo where bookID ='" + bkId + "' ", con);
                con.Open();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataSet dataset = new DataSet();
                dataAdapter.Fill(dataset);
                rowId = int.Parse(dataset.Tables[0].Rows[0][0].ToString());
                txtBookTitle.Text = dataset.Tables[0].Rows[0][1].ToString();
                txtAuthorName.Text = dataset.Tables[0].Rows[0][2].ToString();
                txtPublisher.Text = dataset.Tables[0].Rows[0][3].ToString();
                txtPurchaseDate.Text = dataset.Tables[0].Rows[0][4].ToString();
                txtPrice.Text = dataset.Tables[0].Rows[0][5].ToString();
                txtCategory.Text = dataset.Tables[0].Rows[0][6].ToString();
                txtQuantity.Text = dataset.Tables[0].Rows[0][7].ToString();
                txtISBN.Text = dataset.Tables[0].Rows[0][8].ToString();

            }
        }

        private void txtSearchButton_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text != string.Empty)
            {
                String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                using (SqlConnection con = new SqlConnection(CS))
                {

                    SqlCommand cmd = new SqlCommand("select *from tblBookInfo where bookTitle like '" + txtSearch.Text + "%'", con);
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

                    SqlCommand cmd = new SqlCommand("select *from tblBookInfo", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    dataGridView1.DataSource = dataset.Tables[0];
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {
                if (MessageBox.Show("Data will be Updated. Do you Want to Confirm", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    SqlCommand cmd = new SqlCommand("update tblBookInfo set bookTitle ='" + txtBookTitle.Text + "', bookAuthor ='" + txtAuthorName.Text + "'" +
                                       ", bookPublisher ='" + txtPublisher.Text + "', bookPurchasedDate = '" + txtPurchaseDate.Value.Date + "', bookPrice =" + float.Parse(txtPrice.Text) + " " +
                                       ", bookQuantity ='" + int.Parse(txtQuantity.Text) + "', bookCategory = '" + txtCategory.Text + "', bookISBN = '" + txtISBN.Text + "' where bookID =" + rowId + " ", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    MessageBox.Show("Book which has ID =  " + bkId + "  is Updated.", " Success" + MessageBoxButtons.OK + MessageBoxIcon.Information);
                    txtBookTitle.Clear();
                    txtAuthorName.Clear();
                    txtPublisher.Clear();
                    txtPrice.Clear();
                    txtISBN.Clear();
                    txtPurchaseDate.Text = string.Empty;
                    txtSearch.Clear();
                    txtCategory.Clear();
                    txtQuantity.Clear();
                }

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {
                if (MessageBox.Show("Data will be deleted. Do you Want to Confirm", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    SqlCommand cmd = new SqlCommand("Delete from tblBookInfo where bookID =" + rowId + " ", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    MessageBox.Show("Book which has ID =  " + bkId + "is Deleted.", " Success" + MessageBoxButtons.OK + MessageBoxIcon.Information);
                    txtBookTitle.Clear();
                    txtAuthorName.Clear();
                    txtPublisher.Clear();
                    txtPrice.Clear();
                    txtISBN.Clear();
                    txtPurchaseDate.Text = string.Empty;
                    txtSearch.Clear();
                    txtCategory.Clear();
                    txtQuantity.Clear();
                }

            }
        }
    }
}
