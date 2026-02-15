using DVLD_Bussiness;
using DVLD_Project.License;
using InternationalLicense_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmInternationalLicenses : Form
    {
        DataTable dt;
        DataView dv;
        public frmInternationalLicenses()
        {
            InitializeComponent();
        }
        private void _RefreshList()
        {
            dt = clsInteLicense.GetAllInternationalLicense();
            dv=dt.DefaultView;
            dataGridView1.DataSource = dv;
            dataGridView1.Columns["InternationalLicenseID"].HeaderText = "Int.License ID";
            dataGridView1.Columns["ApplicationID"].HeaderText = "Application ID";
            dataGridView1.Columns["DriverID"].HeaderText = "Driver ID";
            dataGridView1.Columns[3].HeaderText = "L.License ID";
            dataGridView1.Columns[4].HeaderText = "Issue Date";
            dataGridView1.Columns[5].HeaderText = "Expiration Date";
            dataGridView1.Columns[6].HeaderText = "Is Active";
            dataGridView1.Columns[7].Visible =false;
        }
        private void _FilterIsActiveBox()
        {
            string val = comboBox1.SelectedItem.ToString();
            if (val == "All")
            {
                dv.RowFilter = "";
            }
            else if (val == "Yes")
            {
                dv.RowFilter = "IsActive=true";
            }
            else
            {
                dv.RowFilter = $"IsActive = false";

            }
        }
        private void _Filter()
        {
            string value = maskedTextBox1.Text.Trim();
            if (string.IsNullOrEmpty(value))
            {
                dv.RowFilter = "";
                return;
            }
            int index = FilterBox.SelectedIndex;
            switch (index)
            {
                case 1:
                    dv.RowFilter = $"InternationalLicenseID={value}";
                    break;
                case 2:
                    dv.RowFilter = $"ApplicationID={value}";
                    break;
                case 3:
                    dv.RowFilter = $"DriverID ={value}";
                    break;
                case 4:
                    dv.RowFilter = $"IssuedUsingLocalLicenseID = {value}";
                    break;
            }
        }
        private void _IndexChanges()
        {
            int index = FilterBox.SelectedIndex;
            maskedTextBox1.Visible = false;
            comboBox1.Visible = false;
            switch (index)
            {
                case 0:
                    dv.RowFilter = "";
                    maskedTextBox1.Visible = false;
                    comboBox1.Visible = false;
                    return;
                case 1:
                case 2:
                case 3:
                case 4:
                    maskedTextBox1.Visible = true;
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    break;
                case 5:
                    comboBox1.Visible = true;
                    break;
            }
        }
        private void _LoadDataToFilterCombo()
        {
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                if (i == 7||i==4||i==5)
                {
                    continue;
                }
                FilterBox.Items.Add(dataGridView1.Columns[i].HeaderText);
            }
            FilterBox.SelectedIndex = 0;
        }
        private void frmInternationalLicenses_Load(object sender, EventArgs e)
        {
            _RefreshList();
            _LoadDataToFilterCombo();
        }

        private void FilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _IndexChanges();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            _Filter();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            _FilterIsActiveBox();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int driverid = (int)dataGridView1.CurrentRow.Cells[2].Value;
            int personid = clsDrivers.Find(driverid).PersonID; 
            frmLicenseHistory frm = new frmLicenseHistory(personid);
            frm.ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int driverid = (int)dataGridView1.CurrentRow.Cells[2].Value;
            int personid = clsDrivers.Find(driverid).PersonID;
            PersonInfoFrm frm= new PersonInfoFrm(personid);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int intlicenseid = (int)dataGridView1.CurrentRow.Cells[0].Value;
            frmInternationalLicenseInfo frm =new frmInternationalLicenseInfo(intlicenseid);
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApp frm = new frmNewInternationalLicenseApp();
            frm.ShowDialog();
        }
    }
}
