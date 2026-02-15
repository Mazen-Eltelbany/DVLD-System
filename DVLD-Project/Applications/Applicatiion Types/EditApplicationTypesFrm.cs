using DVLD_Bussiness;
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
    public partial class EditApplicationTypesFrm : Form
    {
        private int _typeid;
        clsApplicationTypes type;
        public EditApplicationTypesFrm(int typeid)
        {
            InitializeComponent();
            this._typeid = typeid;
            type = clsApplicationTypes.Find(typeid);
            if (type == null)
            {
                MessageBox.Show("Application Type not found", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
        private void Updatetype()
        {
            if (type == null)
            {
                return;
            }
            type.Title = txtTitle.Text;
            type.Fees = Convert.ToDouble(mtxtFees.Text);
            if (type.Update())
            {
                MessageBox.Show("Data Saved Successfully");
            }
            else
            {
                MessageBox.Show("Update Failed");
            }
        }
        private void EditApplicationTypesFrm_Load(object sender, EventArgs e)
        {
            lbID.Text = _typeid.ToString();
            txtTitle.Text = type.Title;
            mtxtFees.Text =type.Fees.ToString();
            mtxtFees.PromptChar=' ';
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Updatetype();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
