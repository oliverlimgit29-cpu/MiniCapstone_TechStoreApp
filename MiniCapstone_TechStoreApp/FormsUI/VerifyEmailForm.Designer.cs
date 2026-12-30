namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class VerifyEmailForm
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
            this.btnVerify = new ReaLTaiizor.Controls.DungeonButtonLeft();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            this.AirFormEmailVerify = new ReaLTaiizor.Forms.AirForm();
            this.foreverClose1 = new ReaLTaiizor.Controls.ForeverClose();
            this.pnlVerifyEmail = new ReaLTaiizor.Controls.Panel();
            this.linkLblResendCode = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.dungeonLabel5 = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtCode6 = new System.Windows.Forms.TextBox();
            this.txtCode5 = new System.Windows.Forms.TextBox();
            this.txtCode4 = new System.Windows.Forms.TextBox();
            this.txtCode3 = new System.Windows.Forms.TextBox();
            this.txtCode2 = new System.Windows.Forms.TextBox();
            this.txtCode1 = new System.Windows.Forms.TextBox();
            this.dungeonLabel3 = new ReaLTaiizor.Controls.DungeonLabel();
            this.linkLblRegister = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.lblWarningVerificationCode = new ReaLTaiizor.Controls.SkyLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.AirFormEmailVerify.SuspendLayout();
            this.pnlVerifyEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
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
            this.btnVerify.Location = new System.Drawing.Point(69, 313);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.PressedColorA = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnVerify.PressedColorB = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnVerify.PressedContourColorA = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnVerify.PressedContourColorB = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnVerify.Size = new System.Drawing.Size(204, 39);
            this.btnVerify.TabIndex = 1;
            this.btnVerify.Text = "Verify";
            this.btnVerify.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
            // 
            // dungeonLabel1
            // 
            this.dungeonLabel1.AutoSize = true;
            this.dungeonLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel1.Location = new System.Drawing.Point(55, 63);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(232, 40);
            this.dungeonLabel1.TabIndex = 2;
            this.dungeonLabel1.Text = "Enter the 6-digit verification code\r\nsent to your email";
            this.dungeonLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dungeonLabel2
            // 
            this.dungeonLabel2.AutoSize = true;
            this.dungeonLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel2.Location = new System.Drawing.Point(110, 177);
            this.dungeonLabel2.Name = "dungeonLabel2";
            this.dungeonLabel2.Size = new System.Drawing.Size(123, 20);
            this.dungeonLabel2.TabIndex = 3;
            this.dungeonLabel2.Text = "Verification Code";
            // 
            // AirFormEmailVerify
            // 
            this.AirFormEmailVerify.BackColor = System.Drawing.Color.Gainsboro;
            this.AirFormEmailVerify.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.AirFormEmailVerify.Controls.Add(this.foreverClose1);
            this.AirFormEmailVerify.Controls.Add(this.pnlVerifyEmail);
            this.AirFormEmailVerify.Controls.Add(this.pictureBox1);
            this.AirFormEmailVerify.Customization = "AAAA/1paWv9ycnL/";
            this.AirFormEmailVerify.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AirFormEmailVerify.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AirFormEmailVerify.Image = null;
            this.AirFormEmailVerify.Location = new System.Drawing.Point(0, 0);
            this.AirFormEmailVerify.MaximumSize = new System.Drawing.Size(1366, 720);
            this.AirFormEmailVerify.MinimumSize = new System.Drawing.Size(112, 35);
            this.AirFormEmailVerify.Movable = true;
            this.AirFormEmailVerify.Name = "AirFormEmailVerify";
            this.AirFormEmailVerify.NoRounding = false;
            this.AirFormEmailVerify.Sizable = true;
            this.AirFormEmailVerify.Size = new System.Drawing.Size(800, 450);
            this.AirFormEmailVerify.SmartBounds = true;
            this.AirFormEmailVerify.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.AirFormEmailVerify.TabIndex = 0;
            this.AirFormEmailVerify.Text = "Email Verification";
            this.AirFormEmailVerify.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.AirFormEmailVerify.Transparent = false;
            this.AirFormEmailVerify.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerificationCode_KeyDown);
            this.AirFormEmailVerify.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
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
            this.foreverClose1.Location = new System.Drawing.Point(770, 16);
            this.foreverClose1.Name = "foreverClose1";
            this.foreverClose1.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.foreverClose1.Size = new System.Drawing.Size(18, 18);
            this.foreverClose1.TabIndex = 13;
            this.foreverClose1.Text = "foreverClose1";
            this.foreverClose1.TextColor = System.Drawing.Color.White;
            // 
            // pnlVerifyEmail
            // 
            this.pnlVerifyEmail.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.pnlVerifyEmail.Controls.Add(this.loadingIndicator);
            this.pnlVerifyEmail.Controls.Add(this.linkLblResendCode);
            this.pnlVerifyEmail.Controls.Add(this.dungeonLabel5);
            this.pnlVerifyEmail.Controls.Add(this.txtCode6);
            this.pnlVerifyEmail.Controls.Add(this.txtCode5);
            this.pnlVerifyEmail.Controls.Add(this.txtCode4);
            this.pnlVerifyEmail.Controls.Add(this.txtCode3);
            this.pnlVerifyEmail.Controls.Add(this.txtCode2);
            this.pnlVerifyEmail.Controls.Add(this.txtCode1);
            this.pnlVerifyEmail.Controls.Add(this.dungeonLabel3);
            this.pnlVerifyEmail.Controls.Add(this.linkLblRegister);
            this.pnlVerifyEmail.Controls.Add(this.dungeonLabel1);
            this.pnlVerifyEmail.Controls.Add(this.btnVerify);
            this.pnlVerifyEmail.Controls.Add(this.dungeonLabel2);
            this.pnlVerifyEmail.Controls.Add(this.lblWarningVerificationCode);
            this.pnlVerifyEmail.EdgeColor = System.Drawing.Color.White;
            this.pnlVerifyEmail.Location = new System.Drawing.Point(234, 12);
            this.pnlVerifyEmail.Name = "pnlVerifyEmail";
            this.pnlVerifyEmail.Padding = new System.Windows.Forms.Padding(5);
            this.pnlVerifyEmail.Size = new System.Drawing.Size(343, 426);
            this.pnlVerifyEmail.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlVerifyEmail.TabIndex = 10;
            this.pnlVerifyEmail.Text = "panel1";
            // 
            // linkLblResendCode
            // 
            this.linkLblResendCode.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblResendCode.AutoSize = true;
            this.linkLblResendCode.BackColor = System.Drawing.Color.Transparent;
            this.linkLblResendCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLblResendCode.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblResendCode.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblResendCode.Location = new System.Drawing.Point(202, 260);
            this.linkLblResendCode.Name = "linkLblResendCode";
            this.linkLblResendCode.Size = new System.Drawing.Size(74, 15);
            this.linkLblResendCode.TabIndex = 39;
            this.linkLblResendCode.TabStop = true;
            this.linkLblResendCode.Text = "Resend code";
            this.linkLblResendCode.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblResendCode.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblResendCode_LinkClicked);
            // 
            // dungeonLabel5
            // 
            this.dungeonLabel5.AutoSize = true;
            this.dungeonLabel5.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel5.Location = new System.Drawing.Point(66, 260);
            this.dungeonLabel5.Name = "dungeonLabel5";
            this.dungeonLabel5.Size = new System.Drawing.Size(140, 15);
            this.dungeonLabel5.TabIndex = 38;
            this.dungeonLabel5.Text = "Did not receive the code?";
            // 
            // txtCode6
            // 
            this.txtCode6.Location = new System.Drawing.Point(244, 205);
            this.txtCode6.MaxLength = 1;
            this.txtCode6.Name = "txtCode6";
            this.txtCode6.Size = new System.Drawing.Size(29, 23);
            this.txtCode6.TabIndex = 36;
            this.txtCode6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCode6.TextChanged += new System.EventHandler(this.VerificationCode_TextChanged);
            this.txtCode6.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerificationCode_KeyDown);
            this.txtCode6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // txtCode5
            // 
            this.txtCode5.Location = new System.Drawing.Point(209, 205);
            this.txtCode5.MaxLength = 1;
            this.txtCode5.Name = "txtCode5";
            this.txtCode5.Size = new System.Drawing.Size(29, 23);
            this.txtCode5.TabIndex = 35;
            this.txtCode5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCode5.TextChanged += new System.EventHandler(this.VerificationCode_TextChanged);
            this.txtCode5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerificationCode_KeyDown);
            this.txtCode5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // txtCode4
            // 
            this.txtCode4.Location = new System.Drawing.Point(174, 205);
            this.txtCode4.MaxLength = 1;
            this.txtCode4.Name = "txtCode4";
            this.txtCode4.Size = new System.Drawing.Size(29, 23);
            this.txtCode4.TabIndex = 34;
            this.txtCode4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCode4.TextChanged += new System.EventHandler(this.VerificationCode_TextChanged);
            this.txtCode4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerificationCode_KeyDown);
            this.txtCode4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // txtCode3
            // 
            this.txtCode3.Location = new System.Drawing.Point(139, 205);
            this.txtCode3.MaxLength = 1;
            this.txtCode3.Name = "txtCode3";
            this.txtCode3.Size = new System.Drawing.Size(29, 23);
            this.txtCode3.TabIndex = 33;
            this.txtCode3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCode3.TextChanged += new System.EventHandler(this.VerificationCode_TextChanged);
            this.txtCode3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerificationCode_KeyDown);
            this.txtCode3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // txtCode2
            // 
            this.txtCode2.Location = new System.Drawing.Point(104, 205);
            this.txtCode2.MaxLength = 1;
            this.txtCode2.Name = "txtCode2";
            this.txtCode2.Size = new System.Drawing.Size(29, 23);
            this.txtCode2.TabIndex = 32;
            this.txtCode2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCode2.TextChanged += new System.EventHandler(this.VerificationCode_TextChanged);
            this.txtCode2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerificationCode_KeyDown);
            this.txtCode2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // txtCode1
            // 
            this.txtCode1.Location = new System.Drawing.Point(69, 205);
            this.txtCode1.MaxLength = 1;
            this.txtCode1.Name = "txtCode1";
            this.txtCode1.Size = new System.Drawing.Size(29, 23);
            this.txtCode1.TabIndex = 31;
            this.txtCode1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCode1.TextChanged += new System.EventHandler(this.VerificationCode_TextChanged);
            this.txtCode1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.VerificationCode_KeyDown);
            this.txtCode1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.VerificationCode_KeyPress);
            // 
            // dungeonLabel3
            // 
            this.dungeonLabel3.AutoSize = true;
            this.dungeonLabel3.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel3.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel3.Location = new System.Drawing.Point(79, 22);
            this.dungeonLabel3.Name = "dungeonLabel3";
            this.dungeonLabel3.Size = new System.Drawing.Size(185, 30);
            this.dungeonLabel3.TabIndex = 25;
            this.dungeonLabel3.Text = "Email Verification";
            // 
            // linkLblRegister
            // 
            this.linkLblRegister.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblRegister.AutoSize = true;
            this.linkLblRegister.BackColor = System.Drawing.Color.Transparent;
            this.linkLblRegister.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.linkLblRegister.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblRegister.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblRegister.Location = new System.Drawing.Point(113, 375);
            this.linkLblRegister.Name = "linkLblRegister";
            this.linkLblRegister.Size = new System.Drawing.Size(116, 20);
            this.linkLblRegister.TabIndex = 10;
            this.linkLblRegister.TabStop = true;
            this.linkLblRegister.Text = "Back to Register";
            this.linkLblRegister.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblRegister_LinkClicked);
            // 
            // lblWarningVerificationCode
            // 
            this.lblWarningVerificationCode.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningVerificationCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningVerificationCode.Location = new System.Drawing.Point(59, 237);
            this.lblWarningVerificationCode.Name = "lblWarningVerificationCode";
            this.lblWarningVerificationCode.Size = new System.Drawing.Size(228, 23);
            this.lblWarningVerificationCode.TabIndex = 24;
            this.lblWarningVerificationCode.Text = "Invalid verification code";
            this.lblWarningVerificationCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWarningVerificationCode.Visible = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.bgFormTest;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(800, 450);
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // parrotControlEllipse1
            // 
            this.parrotControlEllipse1.CornerRadius = 15;
            this.parrotControlEllipse1.EffectedControl = this.pnlVerifyEmail;
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.loadingIndicator.Location = new System.Drawing.Point(114, 156);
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
            // VerifyEmailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AirFormEmailVerify);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.MinimumSize = new System.Drawing.Size(112, 35);
            this.Name = "VerifyEmailForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "themeForm1";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Shown += new System.EventHandler(this.VerifyEmailForm_Shown);
            this.VisibleChanged += new System.EventHandler(this.VerifyEmailForm_VisibleChanged);
            this.Resize += new System.EventHandler(this.VerifyEmailForm_Resize);
            this.AirFormEmailVerify.ResumeLayout(false);
            this.pnlVerifyEmail.ResumeLayout(false);
            this.pnlVerifyEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private ReaLTaiizor.Controls.DungeonButtonLeft btnVerify;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
        private ReaLTaiizor.Forms.AirForm AirFormEmailVerify;
        private ReaLTaiizor.Controls.Panel pnlVerifyEmail;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse1;
        private ReaLTaiizor.Controls.DungeonLinkLabel linkLblRegister;
        private ReaLTaiizor.Controls.SkyLabel lblWarningVerificationCode;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel3;
        private System.Windows.Forms.TextBox txtCode1;
        private System.Windows.Forms.TextBox txtCode6;
        private System.Windows.Forms.TextBox txtCode5;
        private System.Windows.Forms.TextBox txtCode4;
        private System.Windows.Forms.TextBox txtCode3;
        private System.Windows.Forms.TextBox txtCode2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ReaLTaiizor.Controls.DungeonLinkLabel linkLblResendCode;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel5;
        private ReaLTaiizor.Controls.ForeverClose foreverClose1;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
    }
}