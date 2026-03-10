namespace OnlineDrawing
{
    partial class AiDrawForm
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
            this.paintPB = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.paintPB)).BeginInit();
            this.SuspendLayout();
            // 
            // paintPB
            // 
            this.paintPB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paintPB.Location = new System.Drawing.Point(0, 0);
            this.paintPB.Name = "paintPB";
            this.paintPB.Size = new System.Drawing.Size(800, 450);
            this.paintPB.TabIndex = 0;
            this.paintPB.TabStop = false;
            this.paintPB.MouseDown += new System.Windows.Forms.MouseEventHandler(this.paintPB_MouseDown);
            this.paintPB.MouseMove += new System.Windows.Forms.MouseEventHandler(this.paintPB_MouseMove);
            this.paintPB.MouseUp += new System.Windows.Forms.MouseEventHandler(this.paintPB_MouseUp);
            // 
            // AiDrawForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.paintPB);
            this.Name = "AiDrawForm";
            this.Text = "AiDrawForm";
            this.Load += new System.EventHandler(this.AiDrawForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.paintPB)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox paintPB;
    }
}