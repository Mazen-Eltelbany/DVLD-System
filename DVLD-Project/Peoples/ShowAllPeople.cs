using DVLD_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class ShowAllPeople : Form
    {
        DataTable dt;
        DataView dv;
        public ShowAllPeople()
        {
            InitializeComponent();

            Refresh_List();
            FilterBox.SelectedIndex = 0;
        }
        public void Refresh_List()
        {
            dt = clsPeople.GetAllPersons();
            dv = dt.DefaultView;
            dataGridView2.DataSource = dv;
        }

        private void ShowAllPeople_Load(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void FilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = FilterBox.SelectedItem.ToString();

            switch (selected)
            {
                case "ID":
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    break;

                default:
                    maskedTextBox1.Mask = ""; break;
            }
            maskedTextBox1.Visible = selected!="None";
        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            string text = maskedTextBox1.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                dv.RowFilter = "";
                return;
            }
            switch (FilterBox.SelectedItem.ToString())
            {
                case "ID":
                    dv.RowFilter = $"PersonID={text}";
                    break;
                case "NationalID":
                    dv.RowFilter = $"Nationality like '%{text}%'";
                    break;
                case "FirstName":
                    dv.RowFilter = $"FirstName like '%{text}%'";
                    break;
                case "Seconed Name":
                    dv.RowFilter = $"SecondName like '%{text}%'";
                    break;
                case "Third Name":
                    dv.RowFilter = $"ThirdName like '%{text}%'";
                    break;
                case "Last Name":
                    dv.RowFilter = $"LastName like '%{text}%'";
                    break;
                case "Email":
                    dv.RowFilter = $"Email like '%{text}%'";
                    break;
                case "Phone":
                    dv.RowFilter = $"Phone like '%{text}%'";
                    break;

            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddUpdatePersonForm frm=new AddUpdatePersonForm();
            frm.ShowDialog();
            Refresh_List();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want to delete This Person [" + dataGridView2.CurrentRow.Cells[0].Value+"]","Confirm Delete",MessageBoxButtons.OKCancel)==DialogResult.OK) 
            {
                if (clsPeople.DeletePerson((int)dataGridView2.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact Deleted Successfully.");
                    Refresh_List();
                }
                else
                {
                    MessageBox.Show("Person Not Deleted");
                }
            }
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddUpdatePersonForm frm = new AddUpdatePersonForm((int)dataGridView2.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            Refresh_List();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonInfoFrm frm = new PersonInfoFrm((int)dataGridView2.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            Refresh_List();
        }
    }
}
