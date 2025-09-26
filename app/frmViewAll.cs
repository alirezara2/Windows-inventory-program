using Accounting.DataLayer.Context;
using app.anbar;
using app.Karkonan;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Utility.Convertor;

namespace app
{

    public partial class frmViewAll : Form
    {
        public int displayShow = 0;
        public frmViewAll()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            switch (displayShow)
            {
                case 1:
                    frmAddOrEditKarkonan frm1 = new frmAddOrEditKarkonan();
                    if (frm1.ShowDialog() == DialogResult.OK)
                    {
                        BainGrid();
                    }
                    break;
                case 2:
                    frmAddOrEditAnbar frm2 = new frmAddOrEditAnbar();
                    if (frm2.ShowDialog() == DialogResult.OK)
                    {
                        BainGrid();
                    }
                    break;
                default:
                    break;
            }
        }

        private void frmViewAll_Load(object sender, EventArgs e)
        {
            BainGrid();
        }

        private void BainGrid()
        {
            switch (displayShow)
            {
                case 1:
                    dgvkarkonan.Visible = true;
                    dgvkarkonan.AutoGenerateColumns = false;
                    using (UnitOfWork db = new UnitOfWork())
                    {
                        var KarkonanList = db.TNeroRepository.GetAll();
                        var displayList = KarkonanList.Select(n => new
                        {
                            n.Nero_ID,
                            n.Nero_Mobile,
                            n.Nero_FullName,
                            Nero_DateTavalod = n.Nero_DateTavalod.ToShamsi(),
                            Nero_DateAstekhdam = n.Nero_DateAstekhdam.ToShamsi(),

                        }
                        ).ToList();
                        dgvkarkonan.DataSource = displayList;
                    }
                    break;
                case 2:
                    this.Text = "انبار";
                    btnAdd.Text = "بار جدید";
                    btnEdit.Text = "ویرایش بار";
                    btnDelete.Text = "حذف بار";
                    dgvAnbar.Visible = true;
                    dgvAnbar.AutoGenerateColumns = false;
                    using (UnitOfWork db = new UnitOfWork())
                    {
                        var AnbarList = db.AnbarRepository.GetAll();
                        var displayListAnbar = AnbarList.Select(n => new
                        {
                            n.Anbar_ID,
                            n.Anbar_Title,
                            n.Anbar_Cunt,
                            Anbar_Date = n.Anbar_Date.ToShamsi(),
                            n.Anbar_Time,
                            n.Anbar_Shar,
                        }).ToList();
                        dgvAnbar.DataSource = displayListAnbar;
                    }

                    break;
                default:
                    break;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            switch (displayShow)
            {
                case 1:
                    if (dgvkarkonan.CurrentRow != null)
                    {
                        int Nero_ID = int.Parse(dgvkarkonan.CurrentRow.Cells[0].Value.ToString());
                        frmAddOrEditKarkonan frm1 = new frmAddOrEditKarkonan();
                        frm1.Nero_ID = Nero_ID;
                        if (frm1.ShowDialog() == DialogResult.OK)
                        {
                            BainGrid();
                        }
                    }
                    break;
                case 2:
                    if(dgvAnbar.CurrentRow != null)
                    {
                        int Anbar_ID = int.Parse(dgvAnbar.CurrentRow.Cells[0].Value.ToString());
                        frmAddOrEditAnbar frm2 = new frmAddOrEditAnbar();
                        frm2.Anbar_ID = Anbar_ID;
                        if(frm2.ShowDialog()== DialogResult.OK)
                        {
                            BainGrid();
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            switch (displayShow)
            {
                case 1:
                    if (dgvkarkonan.CurrentRow != null)
                    {
                        string name = dgvkarkonan.CurrentRow.Cells[1].Value.ToString();
                        if (RtlMessageBox.Show($"ایا از حذف {name} مطمین هستید", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            using (UnitOfWork db = new UnitOfWork())
                            {

                                int Nero_ID = int.Parse(dgvkarkonan.CurrentRow.Cells[0].Value.ToString());
                                db.TNeroRepository.Delete(Nero_ID);
                                db.Save();
                                BainGrid();
                            }
                        }
                    }
                    else
                    {
                        RtlMessageBox.Show("یک ردیف را انتخاب کنید ", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;
                case 2:
                    if (dgvAnbar.CurrentRow != null)
                    {
                        string name = dgvAnbar.CurrentRow.Cells[1].Value.ToString();
                        if (RtlMessageBox.Show($"ایا از حذف {name} مطمین هستید", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            using(UnitOfWork db = new UnitOfWork())
                            {
                                int Anbar_ID = int.Parse(dgvAnbar.CurrentRow.Cells[0].Value.ToString());
                                db.AnbarRepository.Delete(Anbar_ID);
                                db.Save();
                                BainGrid();
                            }
                        }
                    }
                    else
                    {
                        RtlMessageBox.Show("یک ردیف را انتخاب کنید ", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;
                default:
                    break;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            BainGrid();
        }
    }
}
