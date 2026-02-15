using Applications_BussinessLayer;
using DVLD_Project.Applications.LDL;
using LDL_BussinessLayer;
using LocalDrivingLicense_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestsType_BussinessLayer;

namespace DVLD_Project
{
    public partial class FrmLDLA : Form
    {
        DataTable dt;
        DataView dv;
        clsApplication app;
        clsLDLApplication ldl;
        public FrmLDLA()
        {
            InitializeComponent();
        }
        private void _LoadDataToFilterCombo()
        {
            for(int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                if (i == 4||i==1||i==5)
                {
                    continue;
                }
                FilterBox.Items.Add(dataGridView1.Columns[i].HeaderText);
            }
            FilterBox.SelectedIndex = 0;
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
                    maskedTextBox1.Visible=true;
                    maskedTextBox1.Mask = "0000";
                    maskedTextBox1.PromptChar = ' ';
                    break;
                case 2:
                case 3:
                case 4:
                    maskedTextBox1.Visible = true;
                    maskedTextBox1.Mask = "";
                    break;
                case 5:
                    maskedTextBox1.Visible = true;
                    maskedTextBox1.Mask = "0";
                    maskedTextBox1.PromptChar = ' ';
                    break;
                case 6:
                    comboBox1.Visible=true;
                    break;
            }
        }
        private void _FilterStatus()
        {
            string value=comboBox1.SelectedItem.ToString();
            if (value != "All")
            {
                dv.RowFilter = $"Status like '%{value}%'";
            }
            else
            {
                dv.RowFilter = "";
            }
        }
        private void _Filter()
        {
            string filtercol = "";
            switch (FilterBox.Text)
            {
                case "LDLAppID":
                    filtercol = "LocalDrivingLicenseApplicationID";
                    break;
                case "Driving Class":
                    filtercol = "DrivingClass";
                    break;
                case "National No":
                    filtercol = "NationalNo";
                    break;
                case "Full Name":
                    filtercol = "FullName";
                    break;
                case "Passed Tests":
                    filtercol = "PassedTests";
                    break;
                default:
                    filtercol = "None";
                    break;
            }
            if (maskedTextBox1.Text.Trim() == "" || string.IsNullOrEmpty(maskedTextBox1.Text.Trim()))
            {
                dv.RowFilter = "";
                return;
            }
            if (filtercol == "LocalDrivingLicenseApplicationID")
            {
                dv.RowFilter = string.Format("[{0}] ={1}", filtercol, maskedTextBox1.Text.Trim());
            }
            else
            {
                dv.RowFilter = string.Format("[{0}] like '{1}%'", filtercol, maskedTextBox1.Text.Trim());
            }
        }
        private void _RefreshList()
        {
            dt=clsLDLview.GetAllLDLApplications();
            dv=dt.DefaultView;
            dataGridView1.DataSource= dv;

        }
        private void EnableBtns()
        {
            int ldlid = (int)dataGridView1.CurrentRow.Cells[0].Value;
            clsLDLApplication ldl = clsLDLApplication.Find(ldlid);
            int totalpassedtests= (int)dataGridView1.CurrentRow.Cells[5].Value;
            bool licenseexists = ldl.IsLicenseIssued();
            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled=(totalpassedtests==3)&&!licenseexists;
            showLicenseHistoryToolStripMenuItem.Enabled=(licenseexists);
            editToolStripMenuItem.Enabled=!licenseexists&&(ldl.AppStatus==clsApplication.enStatus.New);
            scheduleTestToolStripMenuItem.Enabled = !licenseexists;
            cancelToolStripMenuItem.Enabled = ldl.AppStatus == clsApplication.enStatus.New;
            deleteToolStripMenuItem.Enabled=ldl.AppStatus == clsApplication.enStatus.New;

            bool passedvisiontest = ldl.DoesPassTestType(TestsType_BussinessLayer.clsTestsType.enTestType.VisionTest);
            bool passedwrittentest = ldl.DoesPassTestType(TestsType_BussinessLayer.clsTestsType.enTestType.WrittenTest);
            bool passedstreettest = ldl.DoesPassTestType(TestsType_BussinessLayer.clsTestsType.enTestType.StreetTest);
            scheduleTestToolStripMenuItem.Enabled = (!passedvisiontest || !passedwrittentest || !passedstreettest)&&(ldl.AppStatus == clsApplication.enStatus.New);
            if (scheduleTestToolStripMenuItem.Enabled)
            {
                scheduleVisionTestToolStripMenuItem.Enabled = !passedvisiontest;
                scheduleWrittenTestToolStripMenuItem.Enabled= passedvisiontest&&!passedwrittentest;
                scheduleStreetTestToolStripMenuItem.Enabled= passedvisiontest&&passedwrittentest&&!passedstreettest;
            }

        }
        private void FrmLDLA_Load(object sender, EventArgs e)
        {
            _RefreshList();
            dataGridView1.Columns[0].HeaderText = "LDLAppID";
            dataGridView1.Columns[1].HeaderText = "Driving Class";
            dataGridView1.Columns[2].HeaderText = "National No";
            dataGridView1.Columns[3].HeaderText = "Full Name";
            dataGridView1.Columns[4].HeaderText = "Application Date";
            dataGridView1.Columns[5].HeaderText = "Passed Tests";
            dataGridView1.Columns[6].HeaderText = "Status";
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
            _FilterStatus();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView1.CurrentRow.Cells[0].Value;
            if (clsLDLApplication.Delete(id))
            {
                MessageBox.Show("Application Deleted SuccessFully");
            }
            else
            {
                MessageBox.Show("Deletion Failed");
            }
            _RefreshList();
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            int id=(int)dataGridView1.CurrentRow.Cells[0].Value;
            ldl=clsLDLApplication.Find(id);
            if (ldl!=null)
            {
                if (ldl.Cancel())
                {
                    MessageBox.Show("Application Cancelled Successfully");
                    _RefreshList();
                }
                else
                {
                    MessageBox.Show("Cancellation Failed");
                }
            }
            else{
                MessageBox.Show("Cancellation Failed");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FrmAddNewLDLApplication frm = new FrmAddNewLDLApplication(-1);
            frm.ShowDialog();
            _RefreshList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
                int ldlid = (int)dataGridView1.CurrentRow.Cells[0].Value;
                FrmAddNewLDLApplication frm = new FrmAddNewLDLApplication(ldlid);
                frm.ShowDialog();
                _RefreshList();
        }


        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
        }
        private void OpenSchedule(clsTestsType.enTestType testtype)
        {
            int ldlappid = (int)dataGridView1.CurrentRow.Cells[0].Value;
            frmListAppointmentTest frm = new frmListAppointmentTest(ldlappid, testtype);
            frm.ShowDialog();
            _RefreshList();
        }
        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenSchedule(clsTestsType.enTestType.VisionTest);
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenSchedule(clsTestsType.enTestType.WrittenTest);
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenSchedule(clsTestsType.enTestType.StreetTest);
        }
        private void scheduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ldlappid = (int)dataGridView1.CurrentRow.Cells[0].Value;
            frmIssueLicenseFirstTime frm = new frmIssueLicenseFirstTime(ldlappid);
            frm.ShowDialog();
            _RefreshList();

        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ldlappid = (int)dataGridView1.CurrentRow.Cells[0].Value;
            int LicenseID=clsLDLApplication.Find(ldlappid).GetActiveLicenseID();
            MessageBox.Show(LicenseID.ToString());
            frmLicenseInfo frm =new frmLicenseInfo(LicenseID);
            frm.ShowDialog();
            _RefreshList();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ldlid = (int)dataGridView1.CurrentRow.Cells[0].Value;
            clsLDLApplication LDL = clsLDLApplication.Find(ldlid);
            frmLicenseHistory frm = new frmLicenseHistory(LDL.PersonID);
            frm.ShowDialog();
            _RefreshList();
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ldlid = (int)dataGridView1.CurrentRow.Cells[0].Value;
            frmLDLAppInfo frm = new frmLDLAppInfo(ldlid);
            frm.ShowDialog();
            _RefreshList();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            EnableBtns();
        }
    }
}
