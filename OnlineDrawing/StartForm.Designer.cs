namespace OnlineDrawing
{
    partial class StartForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.picturePnl = new System.Windows.Forms.Panel();
            this.loginBtn = new Sunny.UI.UIButton();
            this.logoutBtn = new Sunny.UI.UIButton();
            this.backgroundPic = new System.Windows.Forms.PictureBox();
            this.picturePnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundPic)).BeginInit();
            this.SuspendLayout();
            // 
            // picturePnl
            // 
            this.picturePnl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picturePnl.Controls.Add(this.backgroundPic);
            this.picturePnl.Dock = System.Windows.Forms.DockStyle.Top;
            this.picturePnl.Location = new System.Drawing.Point(0, 35);
            this.picturePnl.Name = "picturePnl";
            this.picturePnl.Size = new System.Drawing.Size(750, 345);
            this.picturePnl.TabIndex = 1;
            // 
            // loginBtn
            // 
            this.loginBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loginBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this.loginBtn.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this.loginBtn.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this.loginBtn.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.loginBtn.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.loginBtn.Font = new System.Drawing.Font("宋体", 12F);
            this.loginBtn.Location = new System.Drawing.Point(127, 386);
            this.loginBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.loginBtn.Name = "loginBtn";
            this.loginBtn.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this.loginBtn.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this.loginBtn.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.loginBtn.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.loginBtn.ShowFocusLine = true;
            this.loginBtn.Size = new System.Drawing.Size(128, 50);
            this.loginBtn.Style = Sunny.UI.UIStyle.Custom;
            this.loginBtn.StyleCustomMode = true;
            this.loginBtn.TabIndex = 62;
            this.loginBtn.Text = "登录";
            this.loginBtn.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.loginBtn.Click += new System.EventHandler(this.loginBtn_Click);
            // 
            // logoutBtn
            // 
            this.logoutBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logoutBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.logoutBtn.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.logoutBtn.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.logoutBtn.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.logoutBtn.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.logoutBtn.Font = new System.Drawing.Font("宋体", 12F);
            this.logoutBtn.Location = new System.Drawing.Point(484, 386);
            this.logoutBtn.MinimumSize = new System.Drawing.Size(1, 1);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.logoutBtn.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.logoutBtn.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.logoutBtn.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.logoutBtn.ShowFocusLine = true;
            this.logoutBtn.Size = new System.Drawing.Size(128, 50);
            this.logoutBtn.Style = Sunny.UI.UIStyle.Custom;
            this.logoutBtn.StyleCustomMode = true;
            this.logoutBtn.TabIndex = 65;
            this.logoutBtn.Text = "退出";
            this.logoutBtn.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.logoutBtn.Click += new System.EventHandler(this.logoutBtn_Click);
            // 
            // backgroundPic
            // 
            this.backgroundPic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.backgroundPic.Image = global::OnlineDrawing.Properties.Resources.background;
            this.backgroundPic.Location = new System.Drawing.Point(0, 0);
            this.backgroundPic.Name = "backgroundPic";
            this.backgroundPic.Size = new System.Drawing.Size(750, 345);
            this.backgroundPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.backgroundPic.TabIndex = 0;
            this.backgroundPic.TabStop = false;
            // 
            // StartForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.Add(this.logoutBtn);
            this.Controls.Add(this.loginBtn);
            this.Controls.Add(this.picturePnl);
            this.MaximumSize = new System.Drawing.Size(750, 450);
            this.MinimumSize = new System.Drawing.Size(750, 450);
            this.Name = "StartForm";
            this.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Text = "画笔共舞";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ZoomScaleRect = new System.Drawing.Rectangle(26, 26, 800, 450);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.picturePnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.backgroundPic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox backgroundPic;
        private System.Windows.Forms.Panel picturePnl;
        private Sunny.UI.UIButton loginBtn;
        private Sunny.UI.UIButton logoutBtn;
    }
}

