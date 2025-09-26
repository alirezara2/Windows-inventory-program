using Accounting.DataLayer.Context;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (UnitOfWork db = new UnitOfWork())
            {
                if (!string.IsNullOrWhiteSpace(txtName.Text) && !string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    string username = txtName.Text;
                    string password = txtPass.Text;

                    var ListUser = db.UserRepository.GetAll();
                    var user = ListUser.Where(r => r.User_Password == password && r.User_UserName == username).Select(r => r.User_Cont).ToList();
                    if(user.Count > 0) 
                    {
                        if (user[0] == 1)
                        {
                            MessageBox.Show("مدیر خوش آمدید", "ورود", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmMenoAsli frm1 = new frmMenoAsli();
                            frm1.Display = 1;
                            frm1.ShowDialog();
                            this.Close();
                        }
                        else if (user[0] == 2)
                        {
                            MessageBox.Show("کاربر خوش آمدید", "ورود", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmMenoAsli frm2 = new frmMenoAsli();
                            frm2.Display = 2;
                            frm2.ShowDialog();
                            this.Close();
                        }
                    }                                                                
                    else
                    {
                        MessageBox.Show("نام کاربری یا رمز عبور اشتباه است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("لطفاً نام کاربری و رمز عبور را وارد کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
