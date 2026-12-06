namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class ChangePasswordForm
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
            this.pnlLogin = new ReaLTaiizor.Controls.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.linkLblBackToLogin = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.lblNewPassword = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtNewPassword = new ReaLTaiizor.Controls.DungeonTextBox();
            this.lblConfirmPassword = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtConfirmPassword = new ReaLTaiizor.Controls.DungeonTextBox();
            this.btnChangePassword = new ReaLTaiizor.Controls.DungeonButtonLeft();
            this.airForm1 = new ReaLTaiizor.Forms.AirForm();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.airForm1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLogin
            // 
            this.pnlLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLogin.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.pnlLogin.Controls.Add(this.pictureBox1);
            this.pnlLogin.Controls.Add(this.linkLblBackToLogin);
            this.pnlLogin.Controls.Add(this.lblNewPassword);
            this.pnlLogin.Controls.Add(this.txtNewPassword);
            this.pnlLogin.Controls.Add(this.lblConfirmPassword);
            this.pnlLogin.Controls.Add(this.txtConfirmPassword);
            this.pnlLogin.Controls.Add(this.btnChangePassword);
            this.pnlLogin.EdgeColor = System.Drawing.Color.White;
            this.pnlLogin.Location = new System.Drawing.Point(607, 215);
            this.pnlLogin.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Padding = new System.Windows.Forms.Padding(6);
            this.pnlLogin.Size = new System.Drawing.Size(495, 470);
            this.pnlLogin.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlLogin.TabIndex = 10;
            this.pnlLogin.Text = "panel1";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.Logo_TechyShop2_;
            this.pictureBox1.Location = new System.Drawing.Point(166, 10);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(160, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // linkLblBackToLogin
            // 
            this.linkLblBackToLogin.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblBackToLogin.AutoSize = true;
            this.linkLblBackToLogin.BackColor = System.Drawing.Color.Transparent;
            this.linkLblBackToLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.linkLblBackToLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblBackToLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblBackToLogin.Location = new System.Drawing.Point(214, 394);
            this.linkLblBackToLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.linkLblBackToLogin.Name = "linkLblBackToLogin";
            this.linkLblBackToLogin.Size = new System.Drawing.Size(67, 25);
            this.linkLblBackToLogin.TabIndex = 8;
            this.linkLblBackToLogin.TabStop = true;
            this.linkLblBackToLogin.Text = "Return";
            this.linkLblBackToLogin.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblBackToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblBackToLogin_LinkClicked);
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.lblNewPassword.Location = new System.Drawing.Point(51, 129);
            this.lblNewPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(134, 25);
            this.lblNewPassword.TabIndex = 3;
            this.lblNewPassword.Text = "New Password";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtNewPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtNewPassword.EdgeColor = System.Drawing.Color.White;
            this.txtNewPassword.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtNewPassword.ForeColor = System.Drawing.Color.DimGray;
            this.txtNewPassword.Location = new System.Drawing.Point(56, 158);
            this.txtNewPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtNewPassword.MaxLength = 32767;
            this.txtNewPassword.Multiline = false;
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.ReadOnly = false;
            this.txtNewPassword.Size = new System.Drawing.Size(384, 33);
            this.txtNewPassword.TabIndex = 0;
            this.txtNewPassword.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(51, 228);
            this.lblConfirmPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(164, 25);
            this.lblConfirmPassword.TabIndex = 4;
            this.lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtConfirmPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtConfirmPassword.EdgeColor = System.Drawing.Color.White;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.DimGray;
            this.txtConfirmPassword.Location = new System.Drawing.Point(56, 256);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtConfirmPassword.MaxLength = 32767;
            this.txtConfirmPassword.Multiline = false;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.ReadOnly = false;
            this.txtConfirmPassword.Size = new System.Drawing.Size(384, 33);
            this.txtConfirmPassword.TabIndex = 1;
            this.txtConfirmPassword.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.Transparent;
            this.btnChangePassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnChangePassword.Image = null;
            this.btnChangePassword.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChangePassword.InactiveColorA = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btnChangePassword.InactiveColorB = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.btnChangePassword.Location = new System.Drawing.Point(56, 312);
            this.btnChangePassword.Margin = new System.Windows.Forms.Padding(4);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.PressedColorA = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnChangePassword.PressedColorB = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnChangePassword.PressedContourColorA = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnChangePassword.PressedContourColorB = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnChangePassword.Size = new System.Drawing.Size(384, 59);
            this.btnChangePassword.TabIndex = 6;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // airForm1
            // 
            this.airForm1.BackColor = System.Drawing.Color.Gainsboro;
            this.airForm1.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.airForm1.Controls.Add(this.pnlLogin);
            this.airForm1.Customization = "AAAA/wAAAP9ycnL/";
            this.airForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.airForm1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.airForm1.Image = null;
            this.airForm1.Location = new System.Drawing.Point(0, 0);
            this.airForm1.Margin = new System.Windows.Forms.Padding(4);
            this.airForm1.MaximumSize = new System.Drawing.Size(1708, 900);
            this.airForm1.MinimumSize = new System.Drawing.Size(140, 44);
            this.airForm1.Movable = true;
            this.airForm1.Name = "airForm1";
            this.airForm1.NoRounding = false;
            this.airForm1.Sizable = false;
            this.airForm1.Size = new System.Drawing.Size(1708, 900);
            this.airForm1.SmartBounds = false;
            this.airForm1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.airForm1.TabIndex = 0;
            this.airForm1.Text = "Change Password";
            this.airForm1.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.airForm1.Transparent = false;
            // 
            // parrotControlEllipse1
            // 
            this.parrotControlEllipse1.CornerRadius = 15;
            this.parrotControlEllipse1.EffectedControl = this.pnlLogin;
            // 
            // ChangePasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1708, 900);
            this.Controls.Add(this.airForm1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximumSize = new System.Drawing.Size(1708, 900);
            this.MinimumSize = new System.Drawing.Size(140, 44);
            this.Name = "ChangePasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change Password";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.airForm1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlLogin;
        private ReaLTaiizor.Controls.DungeonLabel lblNewPassword;
        private ReaLTaiizor.Controls.DungeonTextBox txtNewPassword;
        private ReaLTaiizor.Controls.DungeonLabel lblConfirmPassword;
        private ReaLTaiizor.Controls.DungeonTextBox txtConfirmPassword;
        private ReaLTaiizor.Controls.DungeonButtonLeft btnChangePassword;
        private ReaLTaiizor.Controls.DungeonLinkLabel linkLblBackToLogin;
        private ReaLTaiizor.Forms.AirForm airForm1;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}