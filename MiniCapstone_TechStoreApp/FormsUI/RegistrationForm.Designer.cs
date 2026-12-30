namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class RegistrationForm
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
            this.txtUsername = new ReaLTaiizor.Controls.DungeonTextBox();
            this.txtPassword = new ReaLTaiizor.Controls.DungeonTextBox();
            this.txtEmail = new ReaLTaiizor.Controls.DungeonTextBox();
            this.dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel3 = new ReaLTaiizor.Controls.DungeonLabel();
            this.btnRegister = new ReaLTaiizor.Controls.DungeonButtonLeft();
            this.linkLblLogin = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.Register = new ReaLTaiizor.Forms.AirForm();
            this.foreverClose1 = new ReaLTaiizor.Controls.ForeverClose();
            this.pnlRegister = new ReaLTaiizor.Controls.Panel();
            this.loadingIndicator = new ReaLTaiizor.Controls.ProgressIndicator();
            this.label1 = new System.Windows.Forms.Label();
            this.lblWarningUsername = new ReaLTaiizor.Controls.SkyLabel();
            this.lblWarningEmail = new ReaLTaiizor.Controls.SkyLabel();
            this.lblWarningConfirmPassword = new ReaLTaiizor.Controls.SkyLabel();
            this.lblWarningPassword = new ReaLTaiizor.Controls.SkyLabel();
            this.picBoxShowConfirmPassword = new System.Windows.Forms.PictureBox();
            this.txtConfirmPassword = new ReaLTaiizor.Controls.DungeonTextBox();
            this.dungeonLabel4 = new ReaLTaiizor.Controls.DungeonLabel();
            this.picBoxShowPassword = new System.Windows.Forms.PictureBox();
            this.dungeonLabel5 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel6 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel7 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel8 = new ReaLTaiizor.Controls.DungeonLabel();
            this.dungeonLabel9 = new ReaLTaiizor.Controls.DungeonLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.parrotControlEllipse1 = new ReaLTaiizor.Controls.ParrotControlEllipse();
            this.Register.SuspendLayout();
            this.pnlRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxShowConfirmPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxShowPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.Transparent;
            this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtUsername.EdgeColor = System.Drawing.Color.White;
            this.txtUsername.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtUsername.ForeColor = System.Drawing.Color.DimGray;
            this.txtUsername.Location = new System.Drawing.Point(45, 101);
            this.txtUsername.MaxLength = 20;
            this.txtUsername.Multiline = false;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = false;
            this.txtUsername.Size = new System.Drawing.Size(307, 28);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtUsername.UseSystemPasswordChar = false;
            this.txtUsername.TextChanged += new System.EventHandler(this.txtUsername_TextChanged);
            this.txtUsername.Enter += new System.EventHandler(this.txtUsername_Enter);
            this.txtUsername.Leave += new System.EventHandler(this.txtUsername_Leave);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtPassword.EdgeColor = System.Drawing.Color.White;
            this.txtPassword.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.DimGray;
            this.txtPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.txtPassword.Location = new System.Drawing.Point(47, 175);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Multiline = false;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.ReadOnly = false;
            this.txtPassword.Size = new System.Drawing.Size(307, 28);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            this.txtPassword.Enter += new System.EventHandler(this.txtPassword_Enter);
            this.txtPassword.Leave += new System.EventHandler(this.txtPassword_Leave);
            this.txtPassword.Resize += new System.EventHandler(this.RegistrationForm_Resize);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.Transparent;
            this.txtEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtEmail.EdgeColor = System.Drawing.Color.White;
            this.txtEmail.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtEmail.ForeColor = System.Drawing.Color.DimGray;
            this.txtEmail.Location = new System.Drawing.Point(45, 335);
            this.txtEmail.MaxLength = 255;
            this.txtEmail.Multiline = false;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = false;
            this.txtEmail.Size = new System.Drawing.Size(307, 28);
            this.txtEmail.TabIndex = 2;
            this.txtEmail.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtEmail.UseSystemPasswordChar = false;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // dungeonLabel1
            // 
            this.dungeonLabel1.AutoSize = true;
            this.dungeonLabel1.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel1.Location = new System.Drawing.Point(41, 78);
            this.dungeonLabel1.Name = "dungeonLabel1";
            this.dungeonLabel1.Size = new System.Drawing.Size(75, 20);
            this.dungeonLabel1.TabIndex = 3;
            this.dungeonLabel1.Text = "Username";
            // 
            // dungeonLabel2
            // 
            this.dungeonLabel2.AutoSize = true;
            this.dungeonLabel2.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel2.Location = new System.Drawing.Point(41, 152);
            this.dungeonLabel2.Name = "dungeonLabel2";
            this.dungeonLabel2.Size = new System.Drawing.Size(70, 20);
            this.dungeonLabel2.TabIndex = 4;
            this.dungeonLabel2.Text = "Password";
            // 
            // dungeonLabel3
            // 
            this.dungeonLabel3.AutoSize = true;
            this.dungeonLabel3.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel3.Location = new System.Drawing.Point(41, 312);
            this.dungeonLabel3.Name = "dungeonLabel3";
            this.dungeonLabel3.Size = new System.Drawing.Size(46, 20);
            this.dungeonLabel3.TabIndex = 5;
            this.dungeonLabel3.Text = "Email";
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnRegister.Image = null;
            this.btnRegister.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegister.InactiveColorA = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.btnRegister.InactiveColorB = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.btnRegister.Location = new System.Drawing.Point(47, 395);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.PressedColorA = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnRegister.PressedColorB = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.btnRegister.PressedContourColorA = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnRegister.PressedContourColorB = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(167)))), ((int)(((byte)(167)))));
            this.btnRegister.Size = new System.Drawing.Size(307, 47);
            this.btnRegister.TabIndex = 6;
            this.btnRegister.Text = "Register";
            this.btnRegister.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnRegister.EnabledChanged += new System.EventHandler(this.btnRegister_EnabledChanged);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // linkLblLogin
            // 
            this.linkLblLogin.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblLogin.AutoSize = true;
            this.linkLblLogin.BackColor = System.Drawing.Color.Transparent;
            this.linkLblLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.linkLblLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.linkLblLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.linkLblLogin.Location = new System.Drawing.Point(267, 457);
            this.linkLblLogin.Name = "linkLblLogin";
            this.linkLblLogin.Size = new System.Drawing.Size(46, 20);
            this.linkLblLogin.TabIndex = 8;
            this.linkLblLogin.TabStop = true;
            this.linkLblLogin.Text = "Login";
            this.linkLblLogin.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(119)))), ((int)(((byte)(70)))));
            this.linkLblLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLblLogin_LinkClicked);
            // 
            // Register
            // 
            this.Register.BackColor = System.Drawing.Color.Gainsboro;
            this.Register.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Register.Controls.Add(this.foreverClose1);
            this.Register.Controls.Add(this.pnlRegister);
            this.Register.Controls.Add(this.pictureBox1);
            this.Register.Customization = "AAAA/1paWv9ycnL/";
            this.Register.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Register.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Register.Image = null;
            this.Register.Location = new System.Drawing.Point(0, 0);
            this.Register.MaximumSize = new System.Drawing.Size(1366, 720);
            this.Register.MinimumSize = new System.Drawing.Size(112, 35);
            this.Register.Movable = true;
            this.Register.Name = "Register";
            this.Register.NoRounding = false;
            this.Register.Sizable = true;
            this.Register.Size = new System.Drawing.Size(918, 554);
            this.Register.SmartBounds = true;
            this.Register.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Register.TabIndex = 9;
            this.Register.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.Register.Transparent = false;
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
            this.foreverClose1.Location = new System.Drawing.Point(888, 16);
            this.foreverClose1.Name = "foreverClose1";
            this.foreverClose1.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.foreverClose1.Size = new System.Drawing.Size(18, 18);
            this.foreverClose1.TabIndex = 13;
            this.foreverClose1.Text = "foreverClose1";
            this.foreverClose1.TextColor = System.Drawing.Color.White;
            // 
            // pnlRegister
            // 
            this.pnlRegister.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.pnlRegister.Controls.Add(this.loadingIndicator);
            this.pnlRegister.Controls.Add(this.label1);
            this.pnlRegister.Controls.Add(this.lblWarningUsername);
            this.pnlRegister.Controls.Add(this.lblWarningEmail);
            this.pnlRegister.Controls.Add(this.lblWarningConfirmPassword);
            this.pnlRegister.Controls.Add(this.lblWarningPassword);
            this.pnlRegister.Controls.Add(this.picBoxShowConfirmPassword);
            this.pnlRegister.Controls.Add(this.txtConfirmPassword);
            this.pnlRegister.Controls.Add(this.dungeonLabel4);
            this.pnlRegister.Controls.Add(this.picBoxShowPassword);
            this.pnlRegister.Controls.Add(this.dungeonLabel1);
            this.pnlRegister.Controls.Add(this.txtUsername);
            this.pnlRegister.Controls.Add(this.dungeonLabel2);
            this.pnlRegister.Controls.Add(this.txtEmail);
            this.pnlRegister.Controls.Add(this.btnRegister);
            this.pnlRegister.Controls.Add(this.dungeonLabel5);
            this.pnlRegister.Controls.Add(this.dungeonLabel3);
            this.pnlRegister.Controls.Add(this.linkLblLogin);
            this.pnlRegister.Controls.Add(this.txtPassword);
            this.pnlRegister.Controls.Add(this.dungeonLabel6);
            this.pnlRegister.Controls.Add(this.dungeonLabel7);
            this.pnlRegister.Controls.Add(this.dungeonLabel8);
            this.pnlRegister.Controls.Add(this.dungeonLabel9);
            this.pnlRegister.EdgeColor = System.Drawing.Color.White;
            this.pnlRegister.Location = new System.Drawing.Point(242, 29);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Padding = new System.Windows.Forms.Padding(5);
            this.pnlRegister.Size = new System.Drawing.Size(396, 492);
            this.pnlRegister.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.pnlRegister.TabIndex = 9;
            this.pnlRegister.Text = "panel1";
            // 
            // loadingIndicator
            // 
            this.loadingIndicator.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loadingIndicator.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.loadingIndicator.Location = new System.Drawing.Point(141, 189);
            this.loadingIndicator.MinimumSize = new System.Drawing.Size(50, 50);
            this.loadingIndicator.Name = "loadingIndicator";
            this.loadingIndicator.P_AnimationColor = System.Drawing.Color.DimGray;
            this.loadingIndicator.P_AnimationSpeed = 100;
            this.loadingIndicator.P_BaseColor = System.Drawing.Color.DarkGray;
            this.loadingIndicator.Size = new System.Drawing.Size(114, 114);
            this.loadingIndicator.TabIndex = 14;
            this.loadingIndicator.Text = "progressIndicator2";
            this.loadingIndicator.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(132, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 30);
            this.label1.TabIndex = 25;
            this.label1.Text = "Registration";
            // 
            // lblWarningUsername
            // 
            this.lblWarningUsername.AutoSize = true;
            this.lblWarningUsername.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningUsername.Location = new System.Drawing.Point(45, 132);
            this.lblWarningUsername.Name = "lblWarningUsername";
            this.lblWarningUsername.Size = new System.Drawing.Size(248, 12);
            this.lblWarningUsername.TabIndex = 24;
            this.lblWarningUsername.Text = "Username must be between 3-20 characters only";
            this.lblWarningUsername.Visible = false;
            // 
            // lblWarningEmail
            // 
            this.lblWarningEmail.AutoSize = true;
            this.lblWarningEmail.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningEmail.Location = new System.Drawing.Point(45, 366);
            this.lblWarningEmail.Name = "lblWarningEmail";
            this.lblWarningEmail.Size = new System.Drawing.Size(111, 12);
            this.lblWarningEmail.TabIndex = 23;
            this.lblWarningEmail.Text = "Invalid email address";
            this.lblWarningEmail.Visible = false;
            // 
            // lblWarningConfirmPassword
            // 
            this.lblWarningConfirmPassword.AutoSize = true;
            this.lblWarningConfirmPassword.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningConfirmPassword.Location = new System.Drawing.Point(45, 292);
            this.lblWarningConfirmPassword.Name = "lblWarningConfirmPassword";
            this.lblWarningConfirmPassword.Size = new System.Drawing.Size(127, 12);
            this.lblWarningConfirmPassword.TabIndex = 18;
            this.lblWarningConfirmPassword.Text = "Passwords do not match";
            this.lblWarningConfirmPassword.Visible = false;
            // 
            // lblWarningPassword
            // 
            this.lblWarningPassword.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold);
            this.lblWarningPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWarningPassword.Location = new System.Drawing.Point(45, 206);
            this.lblWarningPassword.Name = "lblWarningPassword";
            this.lblWarningPassword.Size = new System.Drawing.Size(309, 31);
            this.lblWarningPassword.TabIndex = 17;
            this.lblWarningPassword.Text = "Password must be betwen 8-20 characters only";
            this.lblWarningPassword.Visible = false;
            // 
            // picBoxShowConfirmPassword
            // 
            this.picBoxShowConfirmPassword.BackColor = System.Drawing.Color.White;
            this.picBoxShowConfirmPassword.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.eyeHideIcon;
            this.picBoxShowConfirmPassword.Location = new System.Drawing.Point(329, 266);
            this.picBoxShowConfirmPassword.Name = "picBoxShowConfirmPassword";
            this.picBoxShowConfirmPassword.Size = new System.Drawing.Size(22, 18);
            this.picBoxShowConfirmPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxShowConfirmPassword.TabIndex = 16;
            this.picBoxShowConfirmPassword.TabStop = false;
            this.picBoxShowConfirmPassword.Click += new System.EventHandler(this.picBoxShowConfirmPassword_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtConfirmPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtConfirmPassword.EdgeColor = System.Drawing.Color.White;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.DimGray;
            this.txtConfirmPassword.Location = new System.Drawing.Point(47, 261);
            this.txtConfirmPassword.MaxLength = 20;
            this.txtConfirmPassword.Multiline = false;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.ReadOnly = false;
            this.txtConfirmPassword.Size = new System.Drawing.Size(307, 28);
            this.txtConfirmPassword.TabIndex = 14;
            this.txtConfirmPassword.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.txtConfirmPassword_TextChanged);
            this.txtConfirmPassword.Leave += new System.EventHandler(this.txtConfirmPassword_Leave);
            // 
            // dungeonLabel4
            // 
            this.dungeonLabel4.AutoSize = true;
            this.dungeonLabel4.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel4.Location = new System.Drawing.Point(41, 238);
            this.dungeonLabel4.Name = "dungeonLabel4";
            this.dungeonLabel4.Size = new System.Drawing.Size(127, 20);
            this.dungeonLabel4.TabIndex = 15;
            this.dungeonLabel4.Text = "Confirm Password";
            // 
            // picBoxShowPassword
            // 
            this.picBoxShowPassword.BackColor = System.Drawing.Color.White;
            this.picBoxShowPassword.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.eyeHideIcon;
            this.picBoxShowPassword.Location = new System.Drawing.Point(329, 180);
            this.picBoxShowPassword.Name = "picBoxShowPassword";
            this.picBoxShowPassword.Size = new System.Drawing.Size(22, 18);
            this.picBoxShowPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoxShowPassword.TabIndex = 13;
            this.picBoxShowPassword.TabStop = false;
            this.picBoxShowPassword.Click += new System.EventHandler(this.picBoxShowPassword_Click);
            // 
            // dungeonLabel5
            // 
            this.dungeonLabel5.AutoSize = true;
            this.dungeonLabel5.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dungeonLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(77)))));
            this.dungeonLabel5.Location = new System.Drawing.Point(93, 457);
            this.dungeonLabel5.Name = "dungeonLabel5";
            this.dungeonLabel5.Size = new System.Drawing.Size(178, 20);
            this.dungeonLabel5.TabIndex = 7;
            this.dungeonLabel5.Text = "Already have an account?";
            // 
            // dungeonLabel6
            // 
            this.dungeonLabel6.AutoSize = true;
            this.dungeonLabel6.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel6.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel6.Location = new System.Drawing.Point(111, 77);
            this.dungeonLabel6.Name = "dungeonLabel6";
            this.dungeonLabel6.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel6.TabIndex = 19;
            this.dungeonLabel6.Text = "*";
            // 
            // dungeonLabel7
            // 
            this.dungeonLabel7.AutoSize = true;
            this.dungeonLabel7.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel7.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel7.Location = new System.Drawing.Point(108, 150);
            this.dungeonLabel7.Name = "dungeonLabel7";
            this.dungeonLabel7.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel7.TabIndex = 20;
            this.dungeonLabel7.Text = "*";
            // 
            // dungeonLabel8
            // 
            this.dungeonLabel8.AutoSize = true;
            this.dungeonLabel8.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel8.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel8.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel8.Location = new System.Drawing.Point(163, 237);
            this.dungeonLabel8.Name = "dungeonLabel8";
            this.dungeonLabel8.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel8.TabIndex = 21;
            this.dungeonLabel8.Text = "*";
            // 
            // dungeonLabel9
            // 
            this.dungeonLabel9.AutoSize = true;
            this.dungeonLabel9.BackColor = System.Drawing.Color.Transparent;
            this.dungeonLabel9.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dungeonLabel9.ForeColor = System.Drawing.Color.Red;
            this.dungeonLabel9.Location = new System.Drawing.Point(83, 310);
            this.dungeonLabel9.Name = "dungeonLabel9";
            this.dungeonLabel9.Size = new System.Drawing.Size(16, 20);
            this.dungeonLabel9.TabIndex = 22;
            this.dungeonLabel9.Text = "*";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::MiniCapstone_TechStoreApp.Properties.Resources.bgFormTest;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(918, 554);
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // parrotControlEllipse1
            // 
            this.parrotControlEllipse1.CornerRadius = 15;
            this.parrotControlEllipse1.EffectedControl = this.pnlRegister;
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(918, 554);
            this.Controls.Add(this.Register);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1366, 720);
            this.MinimumSize = new System.Drawing.Size(112, 35);
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegistrationForm";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.VisibleChanged += new System.EventHandler(this.RegistrationForm_VisibleChanged);
            this.Resize += new System.EventHandler(this.RegistrationForm_Resize);
            this.Register.ResumeLayout(false);
            this.pnlRegister.ResumeLayout(false);
            this.pnlRegister.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxShowConfirmPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxShowPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.DungeonTextBox txtUsername;
        private ReaLTaiizor.Controls.DungeonTextBox txtEmail;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel3;
        private ReaLTaiizor.Controls.DungeonButtonLeft btnRegister;
        private ReaLTaiizor.Controls.DungeonLinkLabel linkLblLogin;
        private ReaLTaiizor.Forms.AirForm Register;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel5;
        private ReaLTaiizor.Controls.Panel pnlRegister;
        private ReaLTaiizor.Controls.ParrotControlEllipse parrotControlEllipse1;
        private System.Windows.Forms.PictureBox picBoxShowPassword;
        private System.Windows.Forms.PictureBox picBoxShowConfirmPassword;
        private ReaLTaiizor.Controls.DungeonTextBox txtConfirmPassword;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel4;
        private ReaLTaiizor.Controls.DungeonTextBox txtPassword;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel6;
        private ReaLTaiizor.Controls.SkyLabel lblWarningConfirmPassword;
        private ReaLTaiizor.Controls.SkyLabel lblWarningPassword;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel7;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel8;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel9;
        private ReaLTaiizor.Controls.SkyLabel lblWarningUsername;
        private ReaLTaiizor.Controls.SkyLabel lblWarningEmail;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ReaLTaiizor.Controls.ForeverClose foreverClose1;
        private ReaLTaiizor.Controls.ProgressIndicator loadingIndicator;
    }
}