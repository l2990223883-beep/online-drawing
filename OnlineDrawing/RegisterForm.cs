using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace OnlineDrawing
{
    public partial class RegisterForm : UIEditForm
    {
        UserAccount userAccount = new UserAccount();
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            LoginForm.loginForm.Show();
        }

        private async void btnOK_Click(object sender, EventArgs e)
        {
            //判空
            foreach (Control control in this.Controls)
            {
                if (control is UITextBox uiTB)
                {
                    if (string.IsNullOrEmpty(uiTB.Text))
                    {
                        this.ShowWarningTip("不能为空");
                        return;
                    }
                }
            }

            if (coPasswordTB.Text != passwordTB.Text)
            {
                this.ShowWarningTip("两次密码不一致");
                return;
            }

            userAccount.UserName = userNameTB.Text;
            userAccount.Password = passwordTB.Text;
            userAccount.NickName = nickNameTB.Text;
            userAccount.Gender = rbMale.Checked ? "男" : "女";


            using (AppDBContext appDB = new AppDBContext())
            {
                try
                {
                    appDB.userTable.Attach(userAccount);
                    appDB.Entry(userAccount).State = System.Data.Entity.EntityState.Added;
                    appDB.SaveChanges();
                    this.ShowSuccessTip("注册成功");

                    await Task.Delay(500);

                    this.Close();
                    LoginForm.loginForm.Show();
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException?.Message.Contains("duplicate key") == true) 
                    {
                        this.ShowWarningTip("该账号已经被注册");
                    }
                }
            }
        }
    }
}
