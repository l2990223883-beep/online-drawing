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
    public partial class MainForm : UIAsideMainFrame
    {
        public MainForm()
        {
           InitializeComponent();

            //绑定MainTabControl
            Aside.TabControl = MainTabControl;

            //添加页面（页面需为UIPage），并编号
            AddPage(new PaintForm(), 1001);
            AddPage(new AiDrawForm(), 1002);
            AddPage(new RecordsForm(), 1003);
            AddPage(new AccountForm(), 1004);

            //添加节点，用编号指向对应画面
            Aside.CreateNode("绘画", 1001);
            Aside.CreateNode("AI绘画", 1002);
            Aside.CreateNode("历史记录", 1003);
            Aside.CreateNode("用户", 1004);

            //默认画面
            Aside.SelectFirst();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 强制清理所有前台和后台线程，彻底杀掉当前应用程序进程
            System.Environment.Exit(0);
            // 或者使用 Application.Exit();
        }
    }
}
