namespace OnlineDrawing
{
    partial class RegisterForm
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
            this.rbFemale = new Sunny.UI.UIRadioButton();
            this.rbMale = new Sunny.UI.UIRadioButton();
            this.genderLbl = new Sunny.UI.UILabel();
            this.userNameTB = new Sunny.UI.UITextBox();
            this.userNameLbl = new Sunny.UI.UILabel();
            this.nickNameTB = new Sunny.UI.UITextBox();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.passwordTB = new Sunny.UI.UITextBox();
            this.passwordLbl = new Sunny.UI.UILabel();
            this.coPasswordTB = new Sunny.UI.UITextBox();
            this.corPasswordLbl = new Sunny.UI.UILabel();
            this.pnlBtm.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtm
            // 
            this.pnlBtm.Location = new System.Drawing.Point(1, 304);
            this.pnlBtm.Size = new System.Drawing.Size(518, 55);
            this.pnlBtm.Style = Sunny.UI.UIStyle.Custom;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(390, 10);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(275, 10);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // rbFemale
            // 
            this.rbFemale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbFemale.Font = new System.Drawing.Font("宋体", 12F);
            this.rbFemale.Location = new System.Drawing.Point(394, 245);
            this.rbFemale.MinimumSize = new System.Drawing.Size(1, 1);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.rbFemale.Size = new System.Drawing.Size(82, 29);
            this.rbFemale.TabIndex = 9;
            this.rbFemale.Text = "女";
            // 
            // rbMale
            // 
            this.rbMale.Checked = true;
            this.rbMale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbMale.Font = new System.Drawing.Font("宋体", 12F);
            this.rbMale.Location = new System.Drawing.Point(252, 246);
            this.rbMale.MinimumSize = new System.Drawing.Size(1, 1);
            this.rbMale.Name = "rbMale";
            this.rbMale.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.rbMale.Size = new System.Drawing.Size(82, 29);
            this.rbMale.TabIndex = 8;
            this.rbMale.Text = "男";
            // 
            // genderLbl
            // 
            this.genderLbl.AutoSize = true;
            this.genderLbl.Font = new System.Drawing.Font("宋体", 12F);
            this.genderLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.genderLbl.Location = new System.Drawing.Point(66, 246);
            this.genderLbl.Name = "genderLbl";
            this.genderLbl.Size = new System.Drawing.Size(68, 28);
            this.genderLbl.TabIndex = 11;
            this.genderLbl.Text = "性别";
            this.genderLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // userNameTB
            // 
            this.userNameTB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.userNameTB.EnterAsTab = true;
            this.userNameTB.Font = new System.Drawing.Font("宋体", 12F);
            this.userNameTB.Location = new System.Drawing.Point(233, 75);
            this.userNameTB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.userNameTB.MinimumSize = new System.Drawing.Size(1, 16);
            this.userNameTB.Name = "userNameTB";
            this.userNameTB.Padding = new System.Windows.Forms.Padding(5);
            this.userNameTB.ShowText = false;
            this.userNameTB.Size = new System.Drawing.Size(258, 29);
            this.userNameTB.TabIndex = 7;
            this.userNameTB.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.userNameTB.Watermark = "";
            // 
            // userNameLbl
            // 
            this.userNameLbl.AutoSize = true;
            this.userNameLbl.Font = new System.Drawing.Font("宋体", 12F);
            this.userNameLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.userNameLbl.Location = new System.Drawing.Point(66, 76);
            this.userNameLbl.Name = "userNameLbl";
            this.userNameLbl.Size = new System.Drawing.Size(68, 28);
            this.userNameLbl.TabIndex = 10;
            this.userNameLbl.Text = "账号";
            this.userNameLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nickNameTB
            // 
            this.nickNameTB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nickNameTB.EnterAsTab = true;
            this.nickNameTB.Font = new System.Drawing.Font("宋体", 12F);
            this.nickNameTB.Location = new System.Drawing.Point(233, 123);
            this.nickNameTB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nickNameTB.MinimumSize = new System.Drawing.Size(1, 16);
            this.nickNameTB.Name = "nickNameTB";
            this.nickNameTB.Padding = new System.Windows.Forms.Padding(5);
            this.nickNameTB.ShowText = false;
            this.nickNameTB.Size = new System.Drawing.Size(258, 29);
            this.nickNameTB.TabIndex = 12;
            this.nickNameTB.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.nickNameTB.Watermark = "";
            // 
            // uiLabel1
            // 
            this.uiLabel1.AutoSize = true;
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(66, 119);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(96, 28);
            this.uiLabel1.TabIndex = 13;
            this.uiLabel1.Text = "用户名";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // passwordTB
            // 
            this.passwordTB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passwordTB.EnterAsTab = true;
            this.passwordTB.Font = new System.Drawing.Font("宋体", 12F);
            this.passwordTB.Location = new System.Drawing.Point(233, 162);
            this.passwordTB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.passwordTB.MinimumSize = new System.Drawing.Size(1, 16);
            this.passwordTB.Name = "passwordTB";
            this.passwordTB.Padding = new System.Windows.Forms.Padding(5);
            this.passwordTB.PasswordChar = '*';
            this.passwordTB.ShowText = false;
            this.passwordTB.Size = new System.Drawing.Size(258, 29);
            this.passwordTB.TabIndex = 14;
            this.passwordTB.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.passwordTB.Watermark = "";
            // 
            // passwordLbl
            // 
            this.passwordLbl.AutoSize = true;
            this.passwordLbl.Font = new System.Drawing.Font("宋体", 12F);
            this.passwordLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.passwordLbl.Location = new System.Drawing.Point(66, 163);
            this.passwordLbl.Name = "passwordLbl";
            this.passwordLbl.Size = new System.Drawing.Size(68, 28);
            this.passwordLbl.TabIndex = 15;
            this.passwordLbl.Text = "密码";
            this.passwordLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // coPasswordTB
            // 
            this.coPasswordTB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.coPasswordTB.EnterAsTab = true;
            this.coPasswordTB.Font = new System.Drawing.Font("宋体", 12F);
            this.coPasswordTB.Location = new System.Drawing.Point(233, 205);
            this.coPasswordTB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.coPasswordTB.MinimumSize = new System.Drawing.Size(1, 16);
            this.coPasswordTB.Name = "coPasswordTB";
            this.coPasswordTB.Padding = new System.Windows.Forms.Padding(5);
            this.coPasswordTB.PasswordChar = '*';
            this.coPasswordTB.ShowText = false;
            this.coPasswordTB.Size = new System.Drawing.Size(258, 29);
            this.coPasswordTB.TabIndex = 14;
            this.coPasswordTB.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.coPasswordTB.Watermark = "";
            // 
            // corPasswordLbl
            // 
            this.corPasswordLbl.AutoSize = true;
            this.corPasswordLbl.Font = new System.Drawing.Font("宋体", 12F);
            this.corPasswordLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.corPasswordLbl.Location = new System.Drawing.Point(66, 206);
            this.corPasswordLbl.Name = "corPasswordLbl";
            this.corPasswordLbl.Size = new System.Drawing.Size(124, 28);
            this.corPasswordLbl.TabIndex = 15;
            this.corPasswordLbl.Text = "确认密码";
            this.corPasswordLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RegisterForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(520, 362);
            this.Controls.Add(this.coPasswordTB);
            this.Controls.Add(this.corPasswordLbl);
            this.Controls.Add(this.passwordTB);
            this.Controls.Add(this.passwordLbl);
            this.Controls.Add(this.nickNameTB);
            this.Controls.Add(this.uiLabel1);
            this.Controls.Add(this.rbFemale);
            this.Controls.Add(this.rbMale);
            this.Controls.Add(this.genderLbl);
            this.Controls.Add(this.userNameTB);
            this.Controls.Add(this.userNameLbl);
            this.Name = "RegisterForm";
            this.Text = "注册";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Controls.SetChildIndex(this.pnlBtm, 0);
            this.Controls.SetChildIndex(this.userNameLbl, 0);
            this.Controls.SetChildIndex(this.userNameTB, 0);
            this.Controls.SetChildIndex(this.genderLbl, 0);
            this.Controls.SetChildIndex(this.rbMale, 0);
            this.Controls.SetChildIndex(this.rbFemale, 0);
            this.Controls.SetChildIndex(this.uiLabel1, 0);
            this.Controls.SetChildIndex(this.nickNameTB, 0);
            this.Controls.SetChildIndex(this.passwordLbl, 0);
            this.Controls.SetChildIndex(this.passwordTB, 0);
            this.Controls.SetChildIndex(this.corPasswordLbl, 0);
            this.Controls.SetChildIndex(this.coPasswordTB, 0);
            this.pnlBtm.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Sunny.UI.UIRadioButton rbFemale;
        private Sunny.UI.UIRadioButton rbMale;
        private Sunny.UI.UILabel genderLbl;
        private Sunny.UI.UITextBox userNameTB;
        private Sunny.UI.UILabel userNameLbl;
        private Sunny.UI.UITextBox nickNameTB;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITextBox passwordTB;
        private Sunny.UI.UILabel passwordLbl;
        private Sunny.UI.UITextBox coPasswordTB;
        private Sunny.UI.UILabel corPasswordLbl;
    }
}