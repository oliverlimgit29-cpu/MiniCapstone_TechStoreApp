namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class ForgotPassword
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
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.linkLblBackToLogin = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.lblSendCode = new System.Windows.Forms.LinkLabel();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtEmail = new ReaLTaiizor.Controls.DungeonTextBox();
            this.txtVerify = new ReaLTaiizor.Controls.DungeonTextBox();
            this.dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            this.btnVerify = new ReaLTaiizor.Controls.DungeonButtonLeft();
            this.dungeonLabel6 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel3 = new ReaLTaiizor.Controls.DungeonLabel();
            this.airForm1 = new ReaLTaiizor.Forms.AirForm();
            this.foreverClose1 = new ReaLTaiizor.Controls.ForeverClose();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.pnlLogin.SuspendLayout();
            this.airForm1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.pnlLogin.Controls.Add(this.loadingIndicator);
            this.pnlLogin.Controls.Add(this.linkLblBackToLogin);
            this.pnlLogin.Controls.Add(this.lblSendCode);
            this.pnlLogin.Controls.Add(this.dungeonLabel1);
            this.pnlLogin.Controls.Add(this.txtEmail);
            this.pnlLogin.Controls.Add(this.txtVerify);
            this.pnlLogin.Controls.Add(this.dungeonLabel2);
            this.pnlLogin.Controls.Add(this.btnVerify);
            this.pnlLogin.Controls.Add(this.dungeonLabel6);
            this.pnlLogin.Controls.Add(this.dungeonLabel3);
            this.pnlLogin.EdgeColor = System.Drawing.Color.White;
            this.pnlLogin.Location = new System.Drawing.Point(210, 12);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Padding = new System.Windows.Forms.Padding(5);
            this.pnlLogin.Size = new System.Drawing.Size(396, 376);
            this.pnlLogin.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlLogin.TabIndex = 10;
            this.pnlLogin.Text = "panel1";
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.loadingIndicator.Location = new System.Drawing.Point(141, 131);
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
            // linkLblBackToLogin
            // 
            this.linkLblBackToLogin.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblBackToLogin.AutoSize = true;
            this.linkLblBackToLogin.BackColor = System.Drawing.Color.Transparent;
            this.linkLblBackToLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.linkLblBackToLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblBackToLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblBackToLogin.Location = new System.Drawing.Point(149, 318);
            this.linkLblBackToLogin.Name = "linkLblBackToLogin";
            this.linkLblBackToLogin.Size = new System.Drawing.Size(99, 20);
            this.linkLblBackToLogin.TabIndex = 9;
            this.linkLblBackToLogin.TabStop = true;
            this.linkLblBackToLogin.Text = "Back to Login";
            this.linkLblBackToLogin.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblBackToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblBackToLogin_LinkClicked);
            // 
            // lblSendCode
            // 
            this.lblSendCode.AutoSize = true;
            this.lblSendCode.BackColor = System.Drawing.Color.Transparent;
            this.lblSendCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSendCode.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.lblSendCode.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblSendCode.Location = new System.Drawing.Point(277, 134);
            this.lblSendCode.Name = "lblSendCode";
            this.lblSendCode.Size = new System.Drawing.Size(75, 19);
            this.lblSendCode.TabIndex = 7;
            this.lblSendCode.TabStop = true;
            this.lblSendCode.Text = "Send Code";
            this.lblSendCode.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.lblSendCode.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblSendCode_LinkClicked);
            // 
            // dungeonLabel1
            // 
            this.dungeonLabel1.AutoSize = true;
            this.dungeonLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel1.Location = new System.Drawing.Point(41, 68);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(46, 20);
            this.dungeonLabel1.TabIndex = 3;
            this.dungeonLabel1.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.Transparent;
            this.txtEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtEmail.EdgeColor = System.Drawing.Color.White;
            this.txtEmail.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtEmail.ForeColor = System.Drawing.Color.DimGray;
            this.txtEmail.Location = new System.Drawing.Point(45, 96);
            this.txtEmail.MaxLength = 255;
            this.txtEmail.Multiline = false;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = false;
            this.txtEmail.Size = new System.Drawing.Size(307, 28);
            this.txtEmail.TabIndex = 0;
            this.txtEmail.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtEmail.UseSystemPasswordChar = false;
            // 
            // txtVerify
            // 
            this.txtVerify.BackColor = System.Drawing.Color.Transparent;
            this.txtVerify.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtVerify.EdgeColor = System.Drawing.Color.White;
            this.txtVerify.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtVerify.ForeColor = System.Drawing.Color.DimGray;
            this.txtVerify.Location = new System.Drawing.Point(45, 188);
            this.txtVerify.MaxLength = 6;
            this.txtVerify.Multiline = false;
            this.txtVerify.Name = "txtVerify";
            this.txtVerify.ReadOnly = false;
            this.txtVerify.Size = new System.Drawing.Size(307, 28);
            this.txtVerify.TabIndex = 1;
            this.txtVerify.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtVerify.UseSystemPasswordChar = false;
            this.txtVerify.TextChanged += new System.EventHandler(this.txtVerify_TextChanged);
            this.txtVerify.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // dungeonLabel2
            // 
            this.dungeonLabel2.AutoSize = true;
            this.dungeonLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel2.Location = new System.Drawing.Point(41, 160);
            this.dungeonLabel2.Name = "dungeonLabel2";
            this.dungeonLabel2.Size = new System.Drawing.Size(85, 20);
            this.dungeonLabel2.TabIndex = 4;
            this.dungeonLabel2.Text = "Verify Code";
            // 
            // btnVerify
            // 
            this.btnVerify.BackColor = System.Drawing.Color.Transparent;
            this.btnVerify.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnVerify.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerify.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnVerify.Image = null;
            this.btnVerify.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVerify.InactiveColorA = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btnVerify.InactiveColorB = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.btnVerify.Location = new System.Drawing.Point(45, 250);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.PressedColorA = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnVerify.PressedColorB = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnVerify.PressedContourColorA = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnVerify.PressedContourColorB = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnVerify.Size = new System.Drawing.Size(307, 47);
            this.btnVerify.TabIndex = 6;
            this.btnVerify.Text = "Verify";
            this.btnVerify.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click_1);
            // 
            // dungeonLabel6
            // 
            this.dungeonLabel6.AutoSize = true;
            this.dungeonLabel6.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel6.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel6.Location = new System.Drawing.Point(83, 66);
            this.dungeonLabel6.Name = "dungeonLabel6";
            this.dungeonLabel6.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel6.TabIndex = 21;
            this.dungeonLabel6.Text = "*";
            // 
            // dungeonLabel3
            // 
            this.dungeonLabel3.AutoSize = true;
            this.dungeonLabel3.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel3.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel3.Location = new System.Drawing.Point(122, 157);
            this.dungeonLabel3.Name = "dungeonLabel3";
            this.dungeonLabel3.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel3.TabIndex = 22;
            this.dungeonLabel3.Text = "*";
            // 
            // airForm1
            // 
            this.airForm1.BackColor = System.Drawing.Color.Gainsboro;
            this.airForm1.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.airForm1.Controls.Add(this.foreverClose1);
            this.airForm1.Controls.Add(this.pnlLogin);
            this.airForm1.Controls.Add(this.pictureBox1);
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
            this.airForm1.Size = new System.Drawing.Size(817, 400);
            this.airForm1.SmartBounds = false;
            this.airForm1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.airForm1.TabIndex = 0;
            this.airForm1.Text = "Email verification";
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
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.bgFormTest;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(817, 400);
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // parrotControlEllipse1
            // 
            this.parrotControlEllipse1.CornerRadius = 15;
            this.parrotControlEllipse1.EffectedControl = this.pnlLogin;
            // 
            // ForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(817, 400);
            this.Controls.Add(this.airForm1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(112, 35);
            this.Name = "ForgotPassword";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Forgot Password";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Resize += new System.EventHandler(this.ForgotPasswordForm_Resize);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.airForm1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel pnlLogin;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonTextBox txtEmail;
        private ReaLTaiizor.Controls.DungeonTextBox txtVerify;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
        private ReaLTaiizor.Controls.DungeonButtonLeft btnVerify;
        private ReaLTaiizor.Forms.AirForm airForm1;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse1;
        private System.Windows.Forms.LinkLabel lblSendCode;
        private ReaLTaiizor.Controls.DungeonLinkLabel linkLblBackToLogin;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel6;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ReaLTaiizor.Controls.ForeverClose foreverClose1;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
    }
}