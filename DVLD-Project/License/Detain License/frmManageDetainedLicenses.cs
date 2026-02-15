using DetainedLicense_Bussiness;
using DVLD_Bussiness;
using License_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmManageDetainedLicenses : Form
    {
        DataTable dt;
        DataView dv;
        public frmManageDetainedLicenses()
        {
            InitializeComponent();
        }
        private void _LoadComboBoxData()
        {
            for (int i = 0; i < dgvdetainlicenses.Columns.Count; i++)
            {
                string name= dgvdetainlicenses.Columns[i].HeaderText;
                if (name== "L.ID" ||name== "D.Date" || name== "Fine Fees"||name== "Release Date")
                {
                    continue;
                }
                FilterBox.Items.Add(name);
            }
            FilterBox.SelectedIndex= 0;
        }
        private void _Refresh_List()
        {
            dt=clsDetainedLicense.GetAllDetainedLicenses();
            dv=dt.DefaultView;
            dgvdetainlicenses.DataSource = dv;
            dgvdetainlicenses.Columns["DetainID"].HeaderText = "D.ID";
            dgvdetainlicenses.Columns["LicenseID"].HeaderText = "L.ID";
            dgvdetainlicenses.Columns["DetainDate"].HeaderText = "D.Date";
            dgvdetainlicenses.Columns["FineFees"].HeaderText = "Fine Fees";
            dgvdetainlicenses.Columns["IsReleased"].HeaderText = "Is Released";
            dgvdetainlicenses.Columns["ReleaseDate"].HeaderText = "Release Date";
            dgvdetainlicenses.Columns["NationalNo"].HeaderText = "N.No";
            dgvdetainlicenses.Columns["FullName"].HeaderText = "Full Name";
            dgvdetainlicenses.Columns["ReleaseApplicationID"].HeaderText = "Release App.ID";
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
                    maskedTextBox1.Visible = true;
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    break;
                case 2:
                    maskedTextBox1.Visible = false;
                    comboBox1.Visible = true;
                    return;
                case 3:
                case 4:
                    maskedTextBox1.Visible = true;
                    maskedTextBox1.Mask = "";
                    break;
                case 5:
                    maskedTextBox1.Visible = true;
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    break;
            }
        }
        private void frmManageDetainedLicenses_Load(object sender, EventArgs e)
        {
            _Refresh_List();
            _LoadComboBoxData();
            comboBox1.SelectedIndex = 0;
        }
        private void _Filter()
        {
            int index = FilterBox.SelectedIndex;
            string value = "";

            if (index == 2) 
            {
                if (comboBox1.SelectedItem == null)
                    return;

                value = comboBox1.SelectedItem.ToString();
            }
            else
            {
                value = maskedTextBox1.Text.Trim();
                if (string.IsNullOrEmpty(value))
                {
                    dv.RowFilter = "";
                    return;
                }
            }
            switch (index)
            {
                case 0:
                    dv.RowFilter = "";
                    break;
                case 1:
                    dv.RowFilter = $"DetainID={value}";
                    break;
                case 2:
                    
                    if (value == "All")
                    {
                        dv.RowFilter = "";
                    }
                    else
                    {
                        bool flag = value == "Yes" ? true : false;
                        dv.RowFilter = $"IsReleased={flag}";
                    }
                    break;
                case 3:
                    dv.RowFilter = $"NationalNo like '%{value}%'";
                    break;
                case 4:
                    dv.RowFilter = $"FullName like '%{value}%'";
                    break;
                case 5:
                    dv.RowFilter = $"ReleaseApplicationID={value}";
                    break;  
            }
        }

        private void FilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _IndexChanges();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string nn = (string)dgvdetainlicenses.CurrentRow.Cells["NationalNo"].Value;
            int personid = clsPeople.Find(nn).PersonID;
            PersonInfoFrm frm = new PersonInfoFrm(personid);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int licenseid = (int)dgvdetainlicenses.CurrentRow.Cells["LicenseID"].Value;
            frmLicenseInfo frm= new frmLicenseInfo(licenseid);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvdetainlicenses.CurrentRow.Cells[1].Value;
            int personid = clsLicense.Find(LicenseID).DriverInfo.PersonID;
            frmLicenseHistory frm=new frmLicenseHistory(personid);
            frm.ShowDialog();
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
            _Filter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
            _Refresh_List();
        }

        private void releaseDetainedLIcenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int licenseid = (int)dgvdetainlicenses.CurrentRow.Cells["LicenseID"].Value;
            frmReleaseLicense frm = new frmReleaseLicense(licenseid);
            frm.ShowDialog();
            _Refresh_List();
        }

        private void dgvdetainlicenses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvdetainlicenses_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm=new frmReleaseLicense();
            frm.ShowDialog();
        }

        private void cms1_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLIcenseToolStripMenuItem.Enabled = !(bool)dgvdetainlicenses.CurrentRow.Cells[3].Value;
        }
    }
}
