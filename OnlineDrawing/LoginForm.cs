using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace OnlineDrawing
{
    public partial class LoginForm : UILoginForm
    {
        public static LoginForm loginForm;
        public UserAccount userAccount;
        
        public LoginForm()
        {
            InitializeComponent();
            loginForm = this;
        }

        private void LoginForm_ButtonLoginClick(object sender, EventArgs e)
        {    
            if (string.IsNullOrEmpty(UserName))
            {
                this.ShowWarningTip("账号不能为空");
                return;
            }
            if (string.IsNullOrEmpty(Password))
            {
                this.ShowWarningTip("密码不能为空");
                return;
            }
            using (AppDBContext appDB = new AppDBContext())
            { 
                userAccount = appDB.userTable.FirstOrDefault(m => m.UserName == UserName && m.Password == Password);
            }
            if (userAccount == null)
            {
                this.ShowErrorTip("账号或密码错误");
            }
            else
            {
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Close();
            }
        }

        private void LoginForm_ButtonCancelClick(object sender, EventArgs e)
        {
            this.Close();
            StartForm.startForm.Show();
        }

        private void lblSubText_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }
    }
}
