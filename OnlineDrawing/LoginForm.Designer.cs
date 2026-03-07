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
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = null;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(750, 450);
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
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
    }
}