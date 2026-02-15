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
    public partial class PersonInfoFrm : Form
    {
        int _personID;
        public PersonInfoFrm(int personID)
        {
            InitializeComponent();
            this._personID = personID;
            ucPersonInfo1.CloseBtn_Click += CloseBtn_Click;

        }
        private void CloseBtn_Click()
        {
            this.Close();
        }

        private void ucPersonInfo1_Load(object sender, EventArgs e)
        {

        }

        private void PersonInfoFrm_Load(object sender, EventArgs e)
        {
            ucPersonInfo1._LoadData(_personID);
        }
    }
}
