namespace LatihanLKS2
{
    partial class FormMain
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
            this.lblName = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnMt = new System.Windows.Forms.Button();
            this.btnMs = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(48, 41);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(0, 38);
            this.lblName.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(449, 90);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(83, 44);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnMt
            // 
            this.btnMt.Location = new System.Drawing.Point(67, 178);
            this.btnMt.Name = "btnMt";
            this.btnMt.Size = new System.Drawing.Size(465, 44);
            this.btnMt.TabIndex = 2;
            this.btnMt.Text = "Master Teacher";
            this.btnMt.UseVisualStyleBackColor = true;
            this.btnMt.Click += new System.EventHandler(this.btnMt_Click);
            // 
            // btnMs
            // 
            this.btnMs.Location = new System.Drawing.Point(67, 228);
            this.btnMs.Name = "btnMs";
            this.btnMs.Size = new System.Drawing.Size(465, 44);
            this.btnMs.TabIndex = 3;
            this.btnMs.Text = "Master Student";
            this.btnMs.UseVisualStyleBackColor = true;
            this.btnMs.Click += new System.EventHandler(this.btnMs_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(606, 348);
            this.Controls.Add(this.btnMs);
            this.Controls.Add(this.btnMt);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblName);
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnMt;
        private System.Windows.Forms.Button btnMs;
    }
}