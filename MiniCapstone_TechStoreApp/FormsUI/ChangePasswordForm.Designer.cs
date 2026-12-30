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
            this.label1 = new System.Windows.Forms.Label();
            this.lblWarningConfirmPassword = new ReaLTaiizor.Controls.SkyLabel();
            this.lblWarningPassword = new ReaLTaiizor.Controls.SkyLabel();
            this.picBoxNewPassword = new System.Windows.Forms.PictureBox();
            this.picBoxConfirmPassword = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.linkLblBackToLogin = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.lblNewPassword = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtNewPassword = new ReaLTaiizor.Controls.DungeonTextBox();
            this.lblConfirmPassword = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtConfirmPassword = new ReaLTaiizor.Controls.DungeonTextBox();
            this.btnChangePassword = new ReaLTaiizor.Controls.DungeonButtonLeft();
            this.dungeonLabel6 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.airForm1 = new ReaLTaiizor.Forms.AirForm();
            this.foreverClose1 = new ReaLTaiizor.Controls.ForeverClose();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxNewPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxConfirmPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.airForm1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.pnlLogin.Controls.Add(this.loadingIndicator);
            this.pnlLogin.Controls.Add(this.label1);
            this.pnlLogin.Controls.Add(this.lblWarningConfirmPassword);
            this.pnlLogin.Controls.Add(this.lblWarningPassword);
            this.pnlLogin.Controls.Add(this.picBoxNewPassword);
            this.pnlLogin.Controls.Add(this.picBoxConfirmPassword);
            this.pnlLogin.Controls.Add(this.pictureBox1);
            this.pnlLogin.Controls.Add(this.linkLblBackToLogin);
            this.pnlLogin.Controls.Add(this.lblNewPassword);
            this.pnlLogin.Controls.Add(this.txtNewPassword);
            this.pnlLogin.Controls.Add(this.lblConfirmPassword);
            this.pnlLogin.Controls.Add(this.txtConfirmPassword);
            this.pnlLogin.Controls.Add(this.btnChangePassword);
            this.pnlLogin.Controls.Add(this.dungeonLabel6);
            this.pnlLogin.Controls.Add(this.dungeonLabel1);
            this.pnlLogin.EdgeColor = System.Drawing.Color.White;
            this.pnlLogin.Location = new System.Drawing.Point(210, 12);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Padding = new System.Windows.Forms.Padding(5);
            this.pnlLogin.Size = new System.Drawing.Size(396, 406);
            this.pnlLogin.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlLogin.TabIndex = 10;
            this.pnlLogin.Text = "panel1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(106, 103);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 30);
            this.label1.TabIndex = 25;
            this.label1.Text = "Change Password";
            // 
            // lblWarningConfirmPassword
            // 
            this.lblWarningConfirmPassword.AutoSize = true;
            this.lblWarningConfirmPassword.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningConfirmPassword.Location = new System.Drawing.Point(43, 283);
            this.lblWarningConfirmPassword.Name = "lblWarningConfirmPassword";
            this.lblWarningConfirmPassword.Size = new System.Drawing.Size(236, 12);
            this.lblWarningConfirmPassword.TabIndex = 19;
            this.lblWarningConfirmPassword.Text = "Password and Confirm Password do not match";
            this.lblWarningConfirmPassword.Visible = false;
            // 
            // lblWarningPassword
            // 
            this.lblWarningPassword.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningPassword.Location = new System.Drawing.Point(43, 199);
            this.lblWarningPassword.Name = "lblWarningPassword";
            this.lblWarningPassword.Size = new System.Drawing.Size(309, 31);
            this.lblWarningPassword.TabIndex = 18;
            this.lblWarningPassword.Text = "Password must be betwen 8-20 characters only";
            this.lblWarningPassword.Visible = false;
            // 
            // picBoxNewPassword
            // 
            this.picBoxNewPassword.BackColor = System.Drawing.Color.White;
            this.picBoxNewPassword.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.eyeHideIcon;
            this.picBoxNewPassword.Location = new System.Drawing.Point(327, 173);
            this.picBoxNewPassword.Name = "picBoxNewPassword";
            this.picBoxNewPassword.Size = new System.Drawing.Size(22, 18);
            this.picBoxNewPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxNewPassword.TabIndex = 25;
            this.picBoxNewPassword.TabStop = false;
            this.picBoxNewPassword.Click += new System.EventHandler(this.picBoxNewPassword_Click);
            // 
            // picBoxConfirmPassword
            // 
            this.picBoxConfirmPassword.BackColor = System.Drawing.Color.White;
            this.picBoxConfirmPassword.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.eyeHideIcon;
            this.picBoxConfirmPassword.Location = new System.Drawing.Point(327, 258);
            this.picBoxConfirmPassword.Name = "picBoxConfirmPassword";
            this.picBoxConfirmPassword.Size = new System.Drawing.Size(22, 18);
            this.picBoxConfirmPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxConfirmPassword.TabIndex = 24;
            this.picBoxConfirmPassword.TabStop = false;
            this.picBoxConfirmPassword.Click += new System.EventHandler(this.picBoxConfirmPassword_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.Logo_TechyShop2_;
            this.pictureBox1.Location = new System.Drawing.Point(133, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(128, 83);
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
            this.linkLblBackToLogin.Location = new System.Drawing.Point(172, 371);
            this.linkLblBackToLogin.Name = "linkLblBackToLogin";
            this.linkLblBackToLogin.Size = new System.Drawing.Size(52, 20);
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
            this.lblNewPassword.Location = new System.Drawing.Point(41, 145);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(104, 20);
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
            this.txtNewPassword.Location = new System.Drawing.Point(45, 168);
            this.txtNewPassword.MaxLength = 20;
            this.txtNewPassword.Multiline = false;
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.ReadOnly = false;
            this.txtNewPassword.Size = new System.Drawing.Size(307, 28);
            this.txtNewPassword.TabIndex = 0;
            this.txtNewPassword.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.TextChanged += new System.EventHandler(this.txtNewPassword_TextChanged);
            this.txtNewPassword.Enter += new System.EventHandler(this.txtPassword_Enter);
            this.txtNewPassword.Leave += new System.EventHandler(this.txtPassword_Leave);
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(41, 230);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(127, 20);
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
            this.txtConfirmPassword.Location = new System.Drawing.Point(45, 253);
            this.txtConfirmPassword.MaxLength = 20;
            this.txtConfirmPassword.Multiline = false;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.ReadOnly = false;
            this.txtConfirmPassword.Size = new System.Drawing.Size(307, 28);
            this.txtConfirmPassword.TabIndex = 1;
            this.txtConfirmPassword.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.txtConfirmPassword_TextChanged);
            this.txtConfirmPassword.Leave += new System.EventHandler(this.txtConfirmPassword_Leave);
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
            this.btnChangePassword.Location = new System.Drawing.Point(45, 313);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.PressedColorA = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnChangePassword.PressedColorB = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnChangePassword.PressedContourColorA = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnChangePassword.PressedContourColorB = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnChangePassword.Size = new System.Drawing.Size(307, 47);
            this.btnChangePassword.TabIndex = 6;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // dungeonLabel6
            // 
            this.dungeonLabel6.AutoSize = true;
            this.dungeonLabel6.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel6.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel6.Location = new System.Drawing.Point(142, 143);
            this.dungeonLabel6.Name = "dungeonLabel6";
            this.dungeonLabel6.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel6.TabIndex = 22;
            this.dungeonLabel6.Text = "*";
            // 
            // dungeonLabel1
            // 
            this.dungeonLabel1.AutoSize = true;
            this.dungeonLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel1.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel1.Location = new System.Drawing.Point(164, 228);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel1.TabIndex = 23;
            this.dungeonLabel1.Text = "*";
            // 
            // airForm1
            // 
            this.airForm1.BackColor = System.Drawing.Color.Gainsboro;
            this.airForm1.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.airForm1.Controls.Add(this.foreverClose1);
            this.airForm1.Controls.Add(this.pnlLogin);
            this.airForm1.Controls.Add(this.pictureBox2);
            this.airForm1.Customization = "AAAA/wAAAP9ycnL/";
            this.airForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.airForm1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.airForm1.Image = null;
            this.airForm1.Location = new System.Drawing.Point(0, 0);
            this.airForm1.MaximumSize = new System.Drawing.Size(1366, 720);
            this.airForm1.MinimumSize = new System.Drawing.Size(112, 35);
            this.airForm1.Movable = true;
            this.airForm1.Name = "airForm1";
            this.airForm1.NoRounding = false;
            this.airForm1.Sizable = false;
            this.airForm1.Size = new System.Drawing.Size(817, 430);
            this.airForm1.SmartBounds = false;
            this.airForm1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.airForm1.TabIndex = 0;
            this.airForm1.Text = "Change Password";
            this.airForm1.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.airForm1.Transparent = false;
            // 
            // foreverClose1
            // 
            this.foreverClose1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.foreverClose1.BackColor = System.Drawing.Color.White;
            this.foreverClose1.BaseColor = System.Drawing.Color.Red;
            this.foreverClose1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.foreverClose1.DefaultLocation = true;
            this.foreverClose1.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.foreverClose1.Font = new System.Drawing.Font("Marlett", 10F);
            this.foreverClose1.Location = new System.Drawing.Point(787, 16);
            this.foreverClose1.Name = "foreverClose1";
            this.foreverClose1.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.foreverClose1.Size = new System.Drawing.Size(18, 18);
            this.foreverClose1.TabIndex = 13;
            this.foreverClose1.Text = "foreverClose1";
            this.foreverClose1.TextColor = System.Drawing.Color.White;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.bgFormTest;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(817, 430);
            this.pictureBox2.TabIndex = 12;
            this.pictureBox2.TabStop = false;
            // 
            // parrotControlEllipse1
            // 
            this.parrotControlEllipse1.CornerRadius = 15;
            this.parrotControlEllipse1.EffectedControl = this.pnlLogin;
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.loadingIndicator.Location = new System.Drawing.Point(141, 146);
            this.loadingIndicator.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicator.Name = "loadingIndicator";
            this.loadingIndicator.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicator.P_AnimationSpeed = 100;
            this.loadingIndicator.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicator.Size = new System.Drawing.Size(114, 114);
            this.loadingIndicator.TabIndex = 15;
            this.loadingIndicator.Text = "progressIndicator2";
            this.loadingIndicator.Visible = false;
            // 
            // ChangePasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(817, 430);
            this.Controls.Add(this.airForm1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.MinimumSize = new System.Drawing.Size(112, 35);
            this.Name = "ChangePasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change Password";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.VisibleChanged += new System.EventHandler(this.ChangePasswordForm_VisibleChanged);
            this.Resize += new System.EventHandler(this.ChangePasswordForm_Resize);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxNewPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxConfirmPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.airForm1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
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
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel6;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private System.Windows.Forms.PictureBox picBoxConfirmPassword;
        private System.Windows.Forms.PictureBox picBoxNewPassword;
        private ReaLTaiizor.Controls.SkyLabel lblWarningPassword;
        private ReaLTaiizor.Controls.SkyLabel lblWarningConfirmPassword;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private ReaLTaiizor.Controls.ForeverClose foreverClose1;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
    }
}