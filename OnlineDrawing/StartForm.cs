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

namespace OnlineDrawing
{
    public partial class StartForm : UIForm
    {
        public static StartForm startForm;
        public StartForm()
        {
            InitializeComponent();
            startForm = this;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Controls.Add(picturePnl);
            picturePnl.Controls.Add(backgroundPic);
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.ShowDialog();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
