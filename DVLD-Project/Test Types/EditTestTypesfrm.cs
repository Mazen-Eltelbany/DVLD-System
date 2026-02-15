using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestsType_BussinessLayer;

namespace DVLD_Project
{
    public partial class EditTestTypesfrm : Form
    {
        clsTestsType test;
        clsTestsType.enTestType testtypeid=clsTestsType.enTestType.VisionTest;
        public EditTestTypesfrm(clsTestsType.enTestType testid)
        {
            InitializeComponent();
            this.testtypeid = testid;
        }
        private void _LoadData()
        {
            test = clsTestsType.Find(testtypeid);
            if (test == null)
            {
                return;
            }
            txtTitle.Text = test.TestTypeTitle;
            mtxtFees.Text = test.TestTypeFees.ToString();
            lbID.Text=test.TestTypeID.ToString();
            txtDesc.Text=test.TestTypeDescription.ToString();
        }
        private void _Update()
        {
            string input = mtxtFees.Text.Replace(" ", "");
            if (!double.TryParse(input, out double fees))
            {
                MessageBox.Show("Enter a valid number for Fees!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtFees.Focus();
                return;
            }
            test.TestTypeFees = fees;
            test.TestTypeTitle=txtTitle.Text;
            test.TestTypeDescription=txtDesc.Text;
            if (test.Update())
            {
                MessageBox.Show("Data Saved Successfully","Updated");
            }
            else
            {
                MessageBox.Show("Updation Failed");
            }
        }
        private void EditTestTypesfrm_Load(object sender, EventArgs e)
        {
            mtxtFees.PromptChar = ' ';
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Update();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
