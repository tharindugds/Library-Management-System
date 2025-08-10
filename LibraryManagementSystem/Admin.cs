using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void toolStripAddNewBook_Click(object sender, EventArgs e)
        {
            BookAdd bookAdd = new BookAdd();
            bookAdd.Show();
        }

        private void toolStripUpdateBooks_Click(object sender, EventArgs e)
        {
            BookUpdate bookUpdate = new BookUpdate();
            bookUpdate.Show();
        }

        private void toolStripAddNewMember_Click(object sender, EventArgs e)
        {
            memberAdd memberAdd = new memberAdd();
            memberAdd.Show();
        }

        private void toolStripUpdateMemberInfo_Click(object sender, EventArgs e)
        {
            MemberUpdate memberUpdate = new MemberUpdate(); 
            memberUpdate.Show();
        }

        private void tooStripIssueBook_Click(object sender, EventArgs e)
        {
            BookIssue bookIssue = new BookIssue();
            bookIssue.Show();
        }

        private void toolStripBookReturn_Click(object sender, EventArgs e)
        {
            BookReturn bookReturn = new BookReturn();
            bookReturn.Show();
        }

        private void completeBookDetailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BookSearch bookSearch = new BookSearch();
            bookSearch.Show();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                if (Application.OpenForms[i].Name != "Home")
                    Application.OpenForms[i].Close();
            }
        }
    }
}
