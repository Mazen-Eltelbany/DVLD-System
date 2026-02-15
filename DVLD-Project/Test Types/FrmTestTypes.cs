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
    public partial class FrmTestTypes : Form
    {
        public FrmTestTypes()
        {
            InitializeComponent();
        }
        private void _RefreshList()
        {
            dataGridView1.DataSource=clsTestsType.GetAllTestsTypes();
        }
        private void FrmTestTypes_Load(object sender, EventArgs e)
        {
            _RefreshList();
            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Title";
            dataGridView1.Columns[2].HeaderText = "Description";
            dataGridView1.Columns[3].HeaderText = "Fees";
            dataGridView1.Columns[1].Width = 250;

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsTestsType.enTestType id = (clsTestsType.enTestType)(dataGridView1.CurrentRow.Cells[0].Value);
            EditTestTypesfrm frm = new EditTestTypesfrm(id);
            frm.ShowDialog();
            _RefreshList();
        }
    }
}
