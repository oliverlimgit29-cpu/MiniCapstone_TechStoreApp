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
            this.lblSendCode = new System.Windows.Forms.LinkLabel();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.txtEmail = new ReaLTaiizor.Controls.DungeonTextBox();
            this.txtVerify = new ReaLTaiizor.Controls.DungeonTextBox();
            this.dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            this.btnVerify = new ReaLTaiizor.Controls.DungeonButtonLeft();
            this.airForm1 = new ReaLTaiizor.Forms.AirForm();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.linkLblBackToLogin = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.pnlLogin.SuspendLayout();
            this.airForm1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.pnlLogin.Controls.Add(this.linkLblBackToLogin);
            this.pnlLogin.Controls.Add(this.lblSendCode);
            this.pnlLogin.Controls.Add(this.dungeonLabel1);
            this.pnlLogin.Controls.Add(this.txtEmail);
            this.pnlLogin.Controls.Add(this.txtVerify);
            this.pnlLogin.Controls.Add(this.dungeonLabel2);
            this.pnlLogin.Controls.Add(this.btnVerify);
            this.pnlLogin.EdgeColor = System.Drawing.Color.White;
            this.pnlLogin.Location = new System.Drawing.Point(263, 15);
            this.pnlLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pnlLogin.Size = new System.Drawing.Size(495, 470);
            this.pnlLogin.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlLogin.TabIndex = 10;
            this.pnlLogin.Text = "panel1";
            // 
            // lblSendCode
            // 
            this.lblSendCode.AutoSize = true;
            this.lblSendCode.BackColor = System.Drawing.Color.Transparent;
            this.lblSendCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSendCode.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.lblSendCode.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblSendCode.Location = new System.Drawing.Point(346, 168);
            this.lblSendCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSendCode.Name = "lblSendCode";
            this.lblSendCode.Size = new System.Drawing.Size(93, 23);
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
            this.dungeonLabel1.Location = new System.Drawing.Point(51, 85);
            this.dungeonLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(58, 25);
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
            this.txtEmail.Location = new System.Drawing.Point(56, 120);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmail.MaxLength = 32767;
            this.txtEmail.Multiline = false;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = false;
            this.txtEmail.Size = new System.Drawing.Size(384, 33);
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
            this.txtVerify.Location = new System.Drawing.Point(56, 235);
            this.txtVerify.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtVerify.MaxLength = 32767;
            this.txtVerify.Multiline = false;
            this.txtVerify.Name = "txtVerify";
            this.txtVerify.ReadOnly = false;
            this.txtVerify.Size = new System.Drawing.Size(384, 33);
            this.txtVerify.TabIndex = 1;
            this.txtVerify.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtVerify.UseSystemPasswordChar = false;
            // 
            // dungeonLabel2
            // 
            this.dungeonLabel2.AutoSize = true;
            this.dungeonLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel2.Location = new System.Drawing.Point(51, 200);
            this.dungeonLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dungeonLabel2.Name = "dungeonLabel2";
            this.dungeonLabel2.Size = new System.Drawing.Size(109, 25);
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
            this.btnVerify.Location = new System.Drawing.Point(56, 312);
            this.btnVerify.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.PressedColorA = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnVerify.PressedColorB = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnVerify.PressedContourColorA = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnVerify.PressedContourColorB = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnVerify.Size = new System.Drawing.Size(384, 59);
            this.btnVerify.TabIndex = 6;
            this.btnVerify.Text = "Verify";
            this.btnVerify.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click_1);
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
            this.airForm1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.airForm1.MaximumSize = new System.Drawing.Size(1708, 900);
            this.airForm1.MinimumSize = new System.Drawing.Size(140, 44);
            this.airForm1.Movable = true;
            this.airForm1.Name = "airForm1";
            this.airForm1.NoRounding = false;
            this.airForm1.Sizable = false;
            this.airForm1.Size = new System.Drawing.Size(1021, 500);
            this.airForm1.SmartBounds = false;
            this.airForm1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.airForm1.TabIndex = 0;
            this.airForm1.Text = "Forgot Password";
            this.airForm1.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.airForm1.Transparent = false;
            // 
            // parrotControlEllipse1
            // 
            this.parrotControlEllipse1.CornerRadius = 15;
            this.parrotControlEllipse1.EffectedControl = this.pnlLogin;
            // 
            // linkLblBackToLogin
            // 
            this.linkLblBackToLogin.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblBackToLogin.AutoSize = true;
            this.linkLblBackToLogin.BackColor = System.Drawing.Color.Transparent;
            this.linkLblBackToLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.linkLblBackToLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblBackToLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblBackToLogin.Location = new System.Drawing.Point(186, 398);
            this.linkLblBackToLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.linkLblBackToLogin.Name = "linkLblBackToLogin";
            this.linkLblBackToLogin.Size = new System.Drawing.Size(125, 25);
            this.linkLblBackToLogin.TabIndex = 9;
            this.linkLblBackToLogin.TabStop = true;
            this.linkLblBackToLogin.Text = "Back to Login";
            this.linkLblBackToLogin.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblBackToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblBackToLogin_LinkClicked);
            // 
            // ForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1021, 500);
            this.Controls.Add(this.airForm1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximumSize = new System.Drawing.Size(1708, 900);
            this.MinimumSize = new System.Drawing.Size(140, 44);
            this.Name = "ForgotPassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Forgot Password";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.airForm1.ResumeLayout(false);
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
    }
}