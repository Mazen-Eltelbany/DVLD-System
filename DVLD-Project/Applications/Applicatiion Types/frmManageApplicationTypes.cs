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
    public partial class frmManageApplicationTypes : Form
    {
        public frmManageApplicationTypes()
        {
            InitializeComponent();
        }
        private void _RefreshList()
        {
            dataGridView1.DataSource = clsApplicationTypes.GetAllTypes();
        }
        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            _RefreshList();
            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].Width = 350;
            dataGridView1.Columns[1].HeaderText = "Title";
            dataGridView1.Columns[2].HeaderText = "Fees";
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id =(int)dataGridView1.CurrentRow.Cells[0].Value;
            EditApplicationTypesFrm frm = new EditApplicationTypesFrm(id);
            frm.ShowDialog();
            _RefreshList();
        }
    }
}
