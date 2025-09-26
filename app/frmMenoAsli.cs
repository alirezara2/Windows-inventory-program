using app.Karkonan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace app
{
    public partial class frmMenoAsli : Form
    {
        public int Display = 0;
        public frmMenoAsli()
        {
            InitializeComponent();
        }

        private void frmMenoAsli_Load(object sender, EventArgs e)
        {
            switch (Display)
            {   
                case 1:
                    btnKarkon.Visible = true;
                    btnSettings.Visible = true;
                    break;
                case 2:
                    break;
                default:
                    break;
            }
        }

        private void btnKarkon_Click(object sender, EventArgs e)
        {
            frmViewAll frm1 = new frmViewAll();
            frm1.displayShow = 1;
            frm1.ShowDialog();
        }

        private void btnAnbar_Click(object sender, EventArgs e)
        {
            frmViewAll frm1 = new frmViewAll();
            frm1.displayShow = 2;
            frm1.ShowDialog();
        }
    }
}
