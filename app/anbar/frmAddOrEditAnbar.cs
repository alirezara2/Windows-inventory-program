using Accounting.DataLayer.Context;
using DataLayer;
using System;
using System.Windows.Forms;
using Utility.Convertor;
namespace app.anbar
{
    public partial class frmAddOrEditAnbar : Form
    {
        public int Anbar_ID = 0;
        public frmAddOrEditAnbar()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (UnitOfWork db = new UnitOfWork())
            {


                TAnbar anbar = new TAnbar()
                {
                    Anbar_Title = txtName.Text,
                    Anbar_Cunt = (long)txtNumber.Value,
                    Anbar_Date = DateConvertor.ToMiladi(txtDate.Text),
                    Anbar_Time = TimeSpan.Parse(txtTime.Text),
                    Anbar_Shar = txtShar.Text
                };
                if (Anbar_ID == 0)
                {
                    db.AnbarRepository.Insert(anbar);
                }
                else
                {
                    anbar.Anbar_ID = Anbar_ID;
                    db.AnbarRepository.Update(anbar);
                }
                db.Save();
                RtlMessageBox.Show("اطلاعات با موفقیت ذخیره شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
        }

        private void frmAddOrEditAnbar_Load(object sender, EventArgs e)
        {
            if (Anbar_ID != 0)
            {
                using (UnitOfWork db = new UnitOfWork())
                {
                    var anbar = db.AnbarRepository.GetById(Anbar_ID);
                    txtName.Text = anbar.Anbar_Title;
                    txtNumber.Value = anbar.Anbar_Cunt;
                    txtDate.Text = anbar.Anbar_Date.ToShamsi();
                    txtTime.Text = anbar.Anbar_Time.ToString();
                    txtShar.Text = anbar.Anbar_Shar;
                }
            }
        }
    }
}
