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
            AddPage(new RecordsForm(), 1002);
            AddPage(new AccountForm(), 1003);

            //添加节点，用编号指向对应画面
            Aside.CreateNode("绘画", 1001);
            Aside.CreateNode("历史记录", 1002);
            Aside.CreateNode("用户", 1003);

            //默认画面
            Aside.SelectFirst();
        }
    }
}
