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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LibraryManagementSystem
{
    public partial class BookIssue : Form
    {
        int counting;
        string memberID;
        public BookIssue()
        {
            InitializeComponent();
        }

        private void txtSearchButton_Click(object sender, EventArgs e)
        {

            if (txtSearch.Text != "")
            {
                String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                using (SqlConnection con = new SqlConnection(CS))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = " select *from tblMemberInfo where memberID='" + txtSearch.Text + "'";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataSet = new DataSet();
                    dataAdapter.Fill(dataSet);
                    
                    cmd.CommandText = " select count(memberID) from tblBookLending where memberID='" + txtSearch.Text + "' and returnDate is null";
                    SqlDataAdapter dataAdapter1 = new SqlDataAdapter(cmd);
                    DataSet dataSet1 = new DataSet();
                    dataAdapter1.Fill(dataSet1);
                    counting = int.Parse(dataSet1.Tables[0].Rows[0][0].ToString());
                    
                    if (dataSet.Tables[0].Rows.Count != 0)
                    {
                        memberID = dataSet.Tables[0].Rows[0][1].ToString();
                        txtFirstName.Text = dataSet.Tables[0].Rows[0][2].ToString();
                        txtLastName.Text = dataSet.Tables[0].Rows[0][3].ToString();
                        txtEmail.Text = dataSet.Tables[0].Rows[0][5].ToString();
                        txtPhoneNumber.Text = dataSet.Tables[0].Rows[0][6].ToString();
                        txtAddress.Text = dataSet.Tables[0].Rows[0][4].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Student Number is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void BookIssue_Load(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand cmd = new SqlCommand(" select bookTitle from tblBookInfo", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        cmbBookTitle.Items.Add(reader.GetString(i));
                    }
                }
                reader.Close();
            }
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text != string.Empty && txtLastName.Text != string.Empty && txtAddress.Text != string.Empty )
            {
                if (cmbBookTitle.SelectedIndex != -1 && counting <= 2)
                {
                    String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                    using (SqlConnection con = new SqlConnection(CS))
                    {   //Int64 contact = Int64.Parse(txtstContact.Text);
                        SqlCommand cmd = new SqlCommand("insert into tblBookLending(memberID,memberFirstName,memberLastName,bookTitle,issueDate,memberEmail,memberPhoneNumber) values('" + txtSearch.Text + "', '" +txtFirstName.Text + "'," +
                       "'" + txtLastName.Text + "', '" + cmbBookTitle.Text + "', '" + txtIssueDate.Value.Date + "', '" + txtEmail.Text + "', '" + int.Parse(txtPhoneNumber.Text) + "' ) ", con);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Book Issued successfully. ", " Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtSearch.Clear();
                        txtFirstName.Clear();
                        txtLastName.Clear();
                        txtEmail.Clear();
                        txtAddress.Clear();
                        txtPhoneNumber.Clear();
                        cmbBookTitle.SelectedIndex = -1;
                        txtIssueDate.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show("No Selected book or" + " Student who has StudentNumber= " + txtSearch.Text + " has reached the maximum book number should be taken. ", "  Error or Max book number", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("There is no Student Number which is entered. Please enter student number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

