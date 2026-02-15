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

namespace DVLD_Project
{
    public partial class FrmDrivers : Form
    {
        DataTable dt;
        DataView dv;
        public FrmDrivers()
        {
            InitializeComponent();
        }
        private void FillFilterComboBox()
        {
            cbfilter.Items.Clear();
            cbfilter.Items.Add("None");
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "CreatedDate")
                {
                    continue;
                }
                cbfilter.Items.Add(col.ColumnName);
            }
        }
        private void _RefreshList()
        {
            dt = clsDrivers.GetAllDrivers();
            dv=dt.DefaultView;
            dataGridView2.DataSource = dv;
            dataGridView2.Columns["NumberOfActiveLicenses"].Width = 150;
            dataGridView2.Columns["FullName"].Width = 200;
            FillFilterComboBox();
        }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void maskedtextbox()
        {
            string item=cbfilter.SelectedItem.ToString();
            switch (item)
            {
                case "None":
                    maskedTextBox1.Visible=false;
                    break;
                case "DriverID":
                    maskedTextBox1.Visible=true;
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    break;
                case "NationalNo":
                case "FullName":
                    maskedTextBox1.Visible= true;
                    maskedTextBox1.Mask = "";
                    break;
                case "NumberOfActiveLicenses":
                    maskedTextBox1.Visible= true;
                    maskedTextBox1.Mask = "00";
                    maskedTextBox1.PromptChar = ' ';
                    break;

            }
        }
        private void _Filter()
        {
            string item = cbfilter.SelectedItem.ToString();
            string text = maskedTextBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                dv.RowFilter = "";
                return;
            }
            switch (item) 
            {
                case "None":
                    dv.RowFilter = "";
                    break;
                case "DriverID":
                    dv.RowFilter = $"DriverID={text}";
                    break;
                case "NationalNo":
                    dv.RowFilter = $"NationalNo like '%{text}%'";
                    break;
                case "FullName":
                    dv.RowFilter = $"FullName like '%{text}%'";
                    break;
                case "NumberOfActiveLicenses":
                    dv.RowFilter = $"NumberOfActiveLicenses={text}";
                    break;
            }
        }

        private void FrmDrivers_Load(object sender, EventArgs e)
        {
            _RefreshList();
            cbfilter.SelectedIndex = 0;
            pictureBox1.ImageLocation = "D:\\Projects\\Drivers.png";
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void cbfilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            maskedtextbox();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            _Filter();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personid = clsDrivers.Find((int)dataGridView2.CurrentRow.Cells[0].Value).PersonID;
            PersonInfoFrm frm=new PersonInfoFrm(personid);
            frm.ShowDialog();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personid = clsDrivers.Find((int)dataGridView2.CurrentRow.Cells[0].Value).PersonID;
            frmLicenseHistory frm = new frmLicenseHistory(personid);
            frm.ShowDialog();
        }
    }
}
