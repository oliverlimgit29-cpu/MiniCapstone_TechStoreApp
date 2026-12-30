namespace MiniCapstone_TechStoreApp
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
            this.pnlLogin = new ReaLTaiizor.Controls.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblWarningUsername = new ReaLTaiizor.Controls.SkyLabel();
            this.lblWarningPassword = new ReaLTaiizor.Controls.SkyLabel();
            this.picBoxShowPassword = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.linkLblForgotPassword = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtUsername = new ReaLTaiizor.Controls.DungeonTextBox();
            this.txtPassword = new ReaLTaiizor.Controls.DungeonTextBox();
            this.dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            this.btnLogin = new ReaLTaiizor.Controls.DungeonButtonLeft();
            this.dungeonLabel5 = new ReaLTaiizor.Controls.DungeonLabel();
            this.linkLblRegister = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.dungeonLabel6 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel3 = new ReaLTaiizor.Controls.DungeonLabel();
            this.airForm1 = new ReaLTaiizor.Forms.AirForm();
            this.foreverClose1 = new ReaLTaiizor.Controls.ForeverClose();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxShowPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.airForm1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.pnlLogin.Controls.Add(this.label1);
            this.pnlLogin.Controls.Add(this.lblWarningUsername);
            this.pnlLogin.Controls.Add(this.lblWarningPassword);
            this.pnlLogin.Controls.Add(this.picBoxShowPassword);
            this.pnlLogin.Controls.Add(this.pictureBox1);
            this.pnlLogin.Controls.Add(this.linkLblForgotPassword);
            this.pnlLogin.Controls.Add(this.dungeonLabel1);
            this.pnlLogin.Controls.Add(this.txtUsername);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.dungeonLabel2);
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlLogin.Controls.Add(this.dungeonLabel5);
            this.pnlLogin.Controls.Add(this.linkLblRegister);
            this.pnlLogin.Controls.Add(this.dungeonLabel6);
            this.pnlLogin.Controls.Add(this.dungeonLabel3);
            this.pnlLogin.EdgeColor = System.Drawing.Color.White;
            this.pnlLogin.Location = new System.Drawing.Point(210, 24);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Padding = new System.Windows.Forms.Padding(5);
            this.pnlLogin.Size = new System.Drawing.Size(396, 433);
            this.pnlLogin.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlLogin.TabIndex = 10;
            this.pnlLogin.Text = "panel1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(164, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 30);
            this.label1.TabIndex = 24;
            this.label1.Text = "Login";
            // 
            // lblWarningUsername
            // 
            this.lblWarningUsername.AutoSize = true;
            this.lblWarningUsername.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningUsername.Location = new System.Drawing.Point(43, 204);
            this.lblWarningUsername.Name = "lblWarningUsername";
            this.lblWarningUsername.Size = new System.Drawing.Size(204, 12);
            this.lblWarningUsername.TabIndex = 23;
            this.lblWarningUsername.Text = "Maximum limit of 20 characters reached";
            this.lblWarningUsername.Visible = false;
            // 
            // lblWarningPassword
            // 
            this.lblWarningPassword.AutoSize = true;
            this.lblWarningPassword.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningPassword.Location = new System.Drawing.Point(43, 283);
            this.lblWarningPassword.Name = "lblWarningPassword";
            this.lblWarningPassword.Size = new System.Drawing.Size(204, 12);
            this.lblWarningPassword.TabIndex = 22;
            this.lblWarningPassword.Text = "Maximum limit of 20 characters reached";
            this.lblWarningPassword.Visible = false;
            // 
            // picBoxShowPassword
            // 
            this.picBoxShowPassword.BackColor = System.Drawing.Color.White;
            this.picBoxShowPassword.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.eyeHideIcon;
            this.picBoxShowPassword.Location = new System.Drawing.Point(327, 257);
            this.picBoxShowPassword.Name = "picBoxShowPassword";
            this.picBoxShowPassword.Size = new System.Drawing.Size(22, 18);
            this.picBoxShowPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxShowPassword.TabIndex = 12;
            this.picBoxShowPassword.TabStop = false;
            this.picBoxShowPassword.Click += new System.EventHandler(this.picBoxShowPassword_Click);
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
            // linkLblForgotPassword
            // 
            this.linkLblForgotPassword.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblForgotPassword.AutoSize = true;
            this.linkLblForgotPassword.BackColor = System.Drawing.Color.Transparent;
            this.linkLblForgotPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.linkLblForgotPassword.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblForgotPassword.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblForgotPassword.Location = new System.Drawing.Point(136, 398);
            this.linkLblForgotPassword.Name = "linkLblForgotPassword";
            this.linkLblForgotPassword.Size = new System.Drawing.Size(125, 20);
            this.linkLblForgotPassword.TabIndex = 9;
            this.linkLblForgotPassword.TabStop = true;
            this.linkLblForgotPassword.Text = "Forgot Password?";
            this.linkLblForgotPassword.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblForgotPassword_LinkClicked);
            // 
            // dungeonLabel1
            // 
            this.dungeonLabel1.AutoSize = true;
            this.dungeonLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel1.Location = new System.Drawing.Point(41, 150);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(75, 20);
            this.dungeonLabel1.TabIndex = 3;
            this.dungeonLabel1.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.Transparent;
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtUsername.EdgeColor = System.Drawing.Color.White;
            this.txtUsername.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtUsername.ForeColor = System.Drawing.Color.DimGray;
            this.txtUsername.Location = new System.Drawing.Point(45, 173);
            this.txtUsername.MaxLength = 20;
            this.txtUsername.Multiline = false;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = false;
            this.txtUsername.Size = new System.Drawing.Size(307, 28);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtUsername.UseSystemPasswordChar = false;
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
            this.txtUsername.Leave += new System.EventHandler(this.txtUsername_Leave);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtPassword.EdgeColor = System.Drawing.Color.White;
            this.txtPassword.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.DimGray;
            this.txtPassword.Location = new System.Drawing.Point(45, 252);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Multiline = false;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.ReadOnly = false;
            this.txtPassword.Size = new System.Drawing.Size(307, 28);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            this.txtPassword.Leave += new System.EventHandler(this.txtPassword_Leave);
            // 
            // dungeonLabel2
            // 
            this.dungeonLabel2.AutoSize = true;
            this.dungeonLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel2.Location = new System.Drawing.Point(41, 229);
            this.dungeonLabel2.Name = "dungeonLabel2";
            this.dungeonLabel2.Size = new System.Drawing.Size(70, 20);
            this.dungeonLabel2.TabIndex = 4;
            this.dungeonLabel2.Text = "Password";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnLogin.Image = null;
            this.btnLogin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogin.InactiveColorA = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btnLogin.InactiveColorB = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.btnLogin.Location = new System.Drawing.Point(45, 313);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.PressedColorA = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnLogin.PressedColorB = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnLogin.PressedContourColorA = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnLogin.PressedContourColorB = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnLogin.Size = new System.Drawing.Size(307, 47);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Login";
            this.btnLogin.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // dungeonLabel5
            // 
            this.dungeonLabel5.AutoSize = true;
            this.dungeonLabel5.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel5.Location = new System.Drawing.Point(87, 373);
            this.dungeonLabel5.Name = "dungeonLabel5";
            this.dungeonLabel5.Size = new System.Drawing.Size(163, 20);
            this.dungeonLabel5.TabIndex = 7;
            this.dungeonLabel5.Text = "Don\'t have an account?";
            // 
            // linkLblRegister
            // 
            this.linkLblRegister.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblRegister.AutoSize = true;
            this.linkLblRegister.BackColor = System.Drawing.Color.Transparent;
            this.linkLblRegister.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.linkLblRegister.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblRegister.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblRegister.Location = new System.Drawing.Point(247, 373);
            this.linkLblRegister.Name = "linkLblRegister";
            this.linkLblRegister.Size = new System.Drawing.Size(63, 20);
            this.linkLblRegister.TabIndex = 8;
            this.linkLblRegister.TabStop = true;
            this.linkLblRegister.Text = "Register";
            this.linkLblRegister.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblRegister_LinkClicked);
            // 
            // dungeonLabel6
            // 
            this.dungeonLabel6.AutoSize = true;
            this.dungeonLabel6.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel6.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel6.Location = new System.Drawing.Point(113, 149);
            this.dungeonLabel6.Name = "dungeonLabel6";
            this.dungeonLabel6.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel6.TabIndex = 20;
            this.dungeonLabel6.Text = "*";
            // 
            // dungeonLabel3
            // 
            this.dungeonLabel3.AutoSize = true;
            this.dungeonLabel3.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel3.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel3.Location = new System.Drawing.Point(108, 228);
            this.dungeonLabel3.Name = "dungeonLabel3";
            this.dungeonLabel3.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel3.TabIndex = 21;
            this.dungeonLabel3.Text = "*";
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
            this.airForm1.Size = new System.Drawing.Size(817, 489);
            this.airForm1.SmartBounds = false;
            this.airForm1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.airForm1.TabIndex = 0;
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
            this.foreverClose1.TabIndex = 12;
            this.foreverClose1.Text = "foreverClose1";
            this.foreverClose1.TextColor = System.Drawing.Color.White;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.bgFormTest;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(817, 489);
            this.pictureBox2.TabIndex = 11;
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
            this.loadingIndicator.Location = new System.Drawing.Point(351, 187);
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
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(817, 489);
            this.Controls.Add(this.loadingIndicator);
            this.Controls.Add(this.airForm1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.MinimumSize = new System.Drawing.Size(112, 35);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.VisibleChanged += new System.EventHandler(this.LoginForm_VisibleChanged);
            this.Resize += new System.EventHandler(this.LoginForm_Resize);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxShowPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.airForm1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlLogin;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonTextBox txtUsername;
        private ReaLTaiizor.Controls.DungeonTextBox txtPassword;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
        private ReaLTaiizor.Controls.DungeonButtonLeft btnLogin;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel5;
        private ReaLTaiizor.Controls.DungeonLinkLabel linkLblRegister;
        private ReaLTaiizor.Forms.AirForm airForm1;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse1;
        private ReaLTaiizor.Controls.DungeonLinkLabel linkLblForgotPassword;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox picBoxShowPassword;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel6;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel3;
        private ReaLTaiizor.Controls.SkyLabel lblWarningUsername;
        private ReaLTaiizor.Controls.SkyLabel lblWarningPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private ReaLTaiizor.Controls.ForeverClose foreverClose1;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
    }
}

