namespace OnlineDrawing
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.roomPortTB = new Sunny.UI.UITextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "画笔共舞";
            // 
            // lblSubText
            // 
            this.lblSubText.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSubText.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblSubText.ForeColor = System.Drawing.Color.Blue;
            this.lblSubText.Location = new System.Drawing.Point(437, 421);
            this.lblSubText.Text = "未有账号，点击注册";
            this.lblSubText.Click += new System.EventHandler(this.lblSubText_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::OnlineDrawing.Properties.Resources.picture1;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 70);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(748, 348);
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.Blue;
            this.uiLabel1.Location = new System.Drawing.Point(12, 421);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(101, 26);
            this.uiLabel1.TabIndex = 11;
            this.uiLabel1.Text = "房间号";
            // 
            // roomPortTB
            // 
            this.roomPortTB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.roomPortTB.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.roomPortTB.Location = new System.Drawing.Point(105, 421);
            this.roomPortTB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.roomPortTB.MinimumSize = new System.Drawing.Size(1, 16);
            this.roomPortTB.Name = "roomPortTB";
            this.roomPortTB.Padding = new System.Windows.Forms.Padding(5);
            this.roomPortTB.ShowText = false;
            this.roomPortTB.Size = new System.Drawing.Size(114, 26);
            this.roomPortTB.TabIndex = 12;
            this.roomPortTB.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.roomPortTB.Watermark = "";
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = null;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.Add(this.roomPortTB);
            this.Controls.Add(this.uiLabel1);
            this.Controls.Add(this.pictureBox1);
            this.IconImage = global::OnlineDrawing.Properties.Resources.background;
            this.Name = "LoginForm";
            this.SubText = "未有账号，点击注册";
            this.Text = "Form1";
            this.Title = "画笔共舞";
            this.ButtonLoginClick += new System.EventHandler(this.LoginForm_ButtonLoginClick);
            this.ButtonCancelClick += new System.EventHandler(this.LoginForm_ButtonCancelClick);
            this.Controls.SetChildIndex(this.pictureBox1, 0);
            this.Controls.SetChildIndex(this.lblTitle, 0);
            this.Controls.SetChildIndex(this.lblSubText, 0);
            this.Controls.SetChildIndex(this.uiPanel1, 0);
            this.Controls.SetChildIndex(this.uiLabel1, 0);
            this.Controls.SetChildIndex(this.roomPortTB, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITextBox roomPortTB;
    }
}