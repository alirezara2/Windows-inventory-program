using Accounting.DataLayer.Context;
using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utility.Convertor;

namespace app.Karkonan
{
    public partial class frmAddOrEditKarkonan : Form
    {
        public int Nero_ID = 0;

        public frmAddOrEditKarkonan()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string shamsiDate = txtDateTavalod.Text.Trim().Replace("_", "").Replace("/", "/");

            if (string.IsNullOrEmpty(shamsiDate) || shamsiDate.Length != 10)
            {
                MessageBox.Show("لطفاً تاریخ را به درستی وارد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DateTime miladiDate = DateConvertor.ToMiladi(shamsiDate);
           
            string shamsiDate2 = txtDateAdd.Text.Trim().Replace("_", "").Replace("/", "/");

            if (string.IsNullOrEmpty(shamsiDate2) || shamsiDate2.Length != 10)
            {
                MessageBox.Show("لطفاً تاریخ را به درستی وارد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DateTime miladiDate2 = DateConvertor.ToMiladi(shamsiDate2);

            using (UnitOfWork db = new UnitOfWork())
            {
                TNero nero = new TNero()
                {
                    Nero_FullName = txtName.Text,
                    Nero_Mobile = (long)txtNumber.Value,
                    Nero_DateTavalod = miladiDate,
                    Nero_DateAstekhdam = miladiDate2,

                };
                if (Nero_ID == 0)
                {
                    db.TNeroRepository.Insert(nero);
                }
                else
                {
                    nero.Nero_ID = Nero_ID;
                    db.TNeroRepository.Update(nero);
                }
                db.Save();
                RtlMessageBox.Show("با موفقیت ثبت شد","موفقیت",MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
        }

        private void frmAddOrEditKarkonan_Load(object sender, EventArgs e)
        {
            if(Nero_ID != 0)
            {
                this.Text = "ویرایش کارکنان";
                btnSave.Text = "ویرایش";
                using (UnitOfWork db = new UnitOfWork())
                {
                    var nero = db.TNeroRepository.GetById(Nero_ID);
                    txtName.Text = nero.Nero_FullName;
                    txtNumber.Value = nero.Nero_Mobile;
                    txtDateAdd.Text = nero.Nero_DateAstekhdam.ToShamsi();
                    txtDateTavalod.Text = nero.Nero_DateTavalod.ToShamsi();
                }
            }
            }
            
    }
}
