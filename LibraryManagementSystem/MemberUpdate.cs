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
    public partial class MemberUpdate : Form
    {
        int memberID;
        int rowId;
        string stNumber;
        public MemberUpdate()
        {
            InitializeComponent();
        }

        private void MemberUpdate_Load(object sender, EventArgs e)
        {
            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(CS))
            {

                SqlCommand cmd = new SqlCommand("select *from tblMemberInfo", con);
                con.Open();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataSet dataset = new DataSet();
                dataAdapter.Fill(dataset);
                dataGridView1.DataSource = dataset.Tables[0];
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].Cells[0].Value != string.Empty)
            {
                memberID = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());

                String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                using (SqlConnection con = new SqlConnection(CS))
                {
                    SqlCommand cmd = new SqlCommand("select *from tblMemberInfo where userID ='" + memberID + "' ", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    rowId = int.Parse(dataset.Tables[0].Rows[0][0].ToString());
                    stNumber = dataset.Tables[0].Rows[0][1].ToString();
                    txtFirstName.Text = dataset.Tables[0].Rows[0][2].ToString();
                    txtLastName.Text = dataset.Tables[0].Rows[0][3].ToString();
                    txtAddress.Text = dataset.Tables[0].Rows[0][4].ToString();
                    txtEmail.Text = dataset.Tables[0].Rows[0][5].ToString();
                    txtPhoneNumber.Text = dataset.Tables[0].Rows[0][6].ToString();
                    txtUsername.Text = dataset.Tables[0].Rows[0][7].ToString();
                    txtPassword.Text = dataset.Tables[0].Rows[0][8].ToString();
                    txtJoinedDate.Text = dataset.Tables[0].Rows[0][9].ToString();
                    txtMemberID.Text = dataset.Tables[0].Rows[0][1].ToString();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text != "")
            {
                String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";
                using (SqlConnection con = new SqlConnection(CS))
                {

                    SqlCommand cmd = new SqlCommand("select *from tblMemberInfo where userFirstName like '" + txtSearch.Text + "%'", con);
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

                    SqlCommand cmd = new SqlCommand("select *from tblMemberInfo", con);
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
                    SqlCommand cmd = new SqlCommand("Update tblMemberInfo set userFirstName ='" + txtFirstName.Text + "', userLastName ='" + txtLastName.Text + "'" +
                                       ", userAddress ='" + txtAddress.Text + "', userEmail = '" + txtEmail.Text + "', userPhoneNumber ='" + txtPhoneNumber.Text + "' " +
                                       ", userUsername ='" + txtUsername.Text + "', userPassword ='" + txtPassword.Text + "', userJoinedDate ='" + txtJoinedDate.Value.Date + "', memberID ='" + txtMemberID.Text + "'  where userID =" + rowId + " ", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    MessageBox.Show("Student who has Number =  " + stNumber + "  is Updated.", " Success" + MessageBoxButtons.OK + MessageBoxIcon.Information);
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtMemberID.Clear();
                    txtAddress.Clear();
                    txtJoinedDate.Text = string.Empty;
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtEmail.Clear();
                    txtPhoneNumber.Clear();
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
                    SqlCommand cmd = new SqlCommand("Delete from tblMemberInfo where userID =" + rowId + " ", con);
                    con.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataSet dataset = new DataSet();
                    dataAdapter.Fill(dataset);
                    MessageBox.Show("Student who has StudentID =  " + stNumber + "  is Deleted.", " Success" + MessageBoxButtons.OK + MessageBoxIcon.Information);

                }

            }
        }
    }
}
