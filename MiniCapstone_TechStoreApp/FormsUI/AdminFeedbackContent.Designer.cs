namespace MiniCapstone_TechStoreApp.FormsUI
{
    partial class AdminFeedbackContent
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
            this.pnlFbackHeader = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnlFbackHeader
            // 
            this.pnlFbackHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(51)))), ((int)(((byte)(63)))));
            this.pnlFbackHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlFbackHeader.Name = "pnlFbackHeader";
            this.pnlFbackHeader.Padding = new System.Windows.Forms.Padding(5);
            this.pnlFbackHeader.Size = new System.Drawing.Size(740, 80);
            this.pnlFbackHeader.TabIndex = 1;
            // 
            // AdminFeedbackContent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 518);
            this.Controls.Add(this.pnlFbackHeader);
            this.Name = "AdminFeedbackContent";
            this.Text = "AdminFeedbackContent";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFbackHeader;
    }
}