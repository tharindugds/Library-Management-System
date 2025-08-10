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
    public partial class memberAdd : Form
    {
        public memberAdd()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            String CS = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Tharindu De Silva\\Desktop\\LibraryManagementSystem\\LibraryManagementSystem\\LibraryManagementSystem\\LMSDataBase.mdf\";Integrated Security=True";

            using (SqlConnection con = new SqlConnection(CS))
            {
                if (txtFirstName.Text != string.Empty && txtLastName.Text != string.Empty && txtStudentID.Text != string.Empty && txtAddress.Text != string.Empty && txtJoinedDate.Text != string.Empty && txtUsername.Text != string.Empty && txtPassword.Text != string.Empty)
                {
                    SqlCommand cmd = new SqlCommand("insert into tblMemberInfo(memberID,userFirstName,userLastName,userAddress,userEmail,userPhoneNumber,userUsername,userPassword,userJoinedDate) values('"+txtStudentID.Text+"','" + txtFirstName.Text + "', '" + txtLastName.Text + "'," +
                   "'" + txtAddress.Text + "', '" + txtEmail.Text + "', '" + int.Parse(txtPhoneNumber.Text) + "', '" + txtUsername.Text + "','"+txtPassword.Text+"','"+txtJoinedDate.Value.Date+"') ", con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("New User Information saved.", " Success" + MessageBoxButtons.OK + MessageBoxIcon.Information);
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtStudentID.Clear();
                    txtAddress.Clear();
                    txtJoinedDate.Text = string.Empty;
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtEmail.Clear();
                    txtPhoneNumber.Clear();
                }
                else
                {
                    MessageBox.Show("Please fill all the required fields.", "Error" + MessageBoxButtons.OK + MessageBoxIcon.Warning);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtStudentID.Clear();
            txtAddress.Clear();
            txtJoinedDate.Text = string.Empty;
            txtUsername.Clear();
            txtPassword.Clear();
            txtEmail.Clear();
            txtPhoneNumber.Clear();
        }
    }
}
