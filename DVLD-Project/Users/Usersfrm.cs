using DVLD_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DVLD_Project
{
    public partial class Usersfrm : Form
    {
        DataTable dt;
        DataView dv;
        public Usersfrm()
        {
            InitializeComponent();
            _RefreshList();
        }
        public void _RefreshList()
        {
            dt = clsUsers.GetAllUsers();
            dv=dt.DefaultView;
            dataGridView2.DataSource = dv;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Usersfrm_Load(object sender, EventArgs e)
        {
            cbfilter.SelectedIndex= 0;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to delete This Person [" + dataGridView2.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsUsers.DeleteUser((int)dataGridView2.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("User Deleted SuccessFully.");
                }
                else
                {
                    MessageBox.Show("User is Not Deleted due to Data Connected to It","Failed");
                }
            }
            _RefreshList();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void maskedTextBox1_VisibleChanged(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            string text=maskedTextBox1.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                dv.RowFilter = "";
                return;
            }
            switch (cbfilter.SelectedItem.ToString())
            {
                case "UserID":
                    dv.RowFilter = $"UserID={text}";
                    break;
                case "PersonID":
                    dv.RowFilter = $"PersonID={text}";
                    break;
                case "Name":
                    dv.RowFilter = $"FullName like'%{text}%'" ;
                    break;
                case "UserName":
                    dv.RowFilter =$"UserName={text}";
                    break;
            }


        }

        private void cbfilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected=cbfilter.SelectedItem.ToString();
            switch (selected)
            {
                case "None":
                    maskedTextBox1.Visible = false;
                    comboBox1.Visible = false;
                    break;
                case "UserID":
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    maskedTextBox1.Visible = true;
                    comboBox1.Visible = false;
                    break;
                case "PersonID":
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    maskedTextBox1.Visible = true;
                    comboBox1.Visible = false;
                    break;
                case "Name":
                    maskedTextBox1.Mask = "";
                    maskedTextBox1.Visible = true;
                    comboBox1.Visible = false;
                    break;
                case "UserName":
                    maskedTextBox1.Mask = "";
                    maskedTextBox1.Visible = true;
                    comboBox1.Visible = false;  
                    break;
                case "IsActive":
                    maskedTextBox1.Visible=false;
                    comboBox1.Visible= true;
                    comboBox1.SelectedItem = 0;
                    break;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboBox1.SelectedItem.ToString();
            if (selected == null)
            {
                return;
            }
            switch (selected)
            {
                case "Yes":
                    dv.RowFilter = "IsActive=true";
                    break;
                case "No":
                    dv.RowFilter = "IsActive=false";
                    break;
            }
        }

        private void showProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm=new frmUserInfo((int)dataGridView2.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm=new frmAddUpdateUser();
            frm.ShowDialog();
            _RefreshList();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePassFrm frm = new ChangePassFrm((int)dataGridView2.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser((int)dataGridView2.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshList();

        }
    }
}
