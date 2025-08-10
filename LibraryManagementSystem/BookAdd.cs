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
    public partial class BookAdd : Form
    {
        public BookAdd()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";

            using (SqlConnection con = new SqlConnection(CS))
            {
                if (txtBookTitle.Text != string.Empty && txtAuthorName.Text != string.Empty && txtPublisher.Text != string.Empty && txtPurchaseDate.Text != string.Empty && txtPrice.Text != string.Empty && txtQuantity.Text != string.Empty && txtISBN.Text != string.Empty)
                {
                    SqlCommand cmd = new SqlCommand("insert into tblBookInfo (bookTitle,bookAuthor,bookPublisher,bookPurchasedDate,bookPrice,bookCategory,bookQuantity,bookISBN) values('" + txtBookTitle.Text + "', '" + txtAuthorName.Text + "'," +
                   "'" + txtPublisher.Text + "', '" + txtPurchaseDate.Value.Date + "', '" + float.Parse(txtPrice.Text) + "','" + txtCategory.Text + "', '" + int.Parse(txtQuantity.Text) + "','" + txtISBN.Text + "') ", con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book Infos saved.", " Success" + MessageBoxButtons.OK + MessageBoxIcon.Information);
                    txtBookTitle.Clear();
                    txtAuthorName.Clear();
                    txtPublisher.Clear();
                    txtQuantity.Clear();
                    txtISBN.Clear();
                    txtPrice.Clear();
                    txtCategory.Clear();
                    txtPurchaseDate.Text = string.Empty;

                }
                else
                {
                    MessageBox.Show("No Info entered.", "Error" , MessageBoxButtons.OK , MessageBoxIcon.Warning);
                }
            }

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
                txtBookTitle.Clear();
                txtAuthorName.Clear();
                txtPublisher.Clear();
                txtQuantity.Clear();
                txtISBN.Clear();
                txtPrice.Clear();
                txtCategory.Clear();
                txtPurchaseDate.Text = string.Empty;
        }
    }
}
