namespace QLDongHo.GUI.Forms.HeThong
{
    partial class FormCauHinhCSDL
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblInfo = new System.Windows.Forms.Label();
            this.txtConnStr = new System.Windows.Forms.TextBox();
            this.btnLocalDefault = new System.Windows.Forms.Button();
            this.btnExpress = new System.Windows.Forms.Button();
            this.btnTestApply = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(25, 65, 165);
            this.lblInfo.Location = new System.Drawing.Point(20, 20);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(346, 17);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Chuỗi kết nối (Connection String) tới CSDL QLDongHo:";
            // 
            // txtConnStr
            // 
            this.txtConnStr.Location = new System.Drawing.Point(20, 48);
            this.txtConnStr.Multiline = true;
            this.txtConnStr.Name = "txtConnStr";
            this.txtConnStr.Size = new System.Drawing.Size(502, 58);
            this.txtConnStr.TabIndex = 1;
            // 
            // btnLocalDefault
            // 
            this.btnLocalDefault.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLocalDefault.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocalDefault.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLocalDefault.Location = new System.Drawing.Point(20, 118);
            this.btnLocalDefault.Name = "btnLocalDefault";
            this.btnLocalDefault.Size = new System.Drawing.Size(130, 30);
            this.btnLocalDefault.TabIndex = 2;
            this.btnLocalDefault.Text = "Mẫu: Local (.)";
            this.btnLocalDefault.UseVisualStyleBackColor = false;
            this.btnLocalDefault.Click += new System.EventHandler(this.BtnLocalDefault_Click);
            // 
            // btnExpress
            // 
            this.btnExpress.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnExpress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExpress.Location = new System.Drawing.Point(158, 118);
            this.btnExpress.Name = "btnExpress";
            this.btnExpress.Size = new System.Drawing.Size(150, 30);
            this.btnExpress.TabIndex = 3;
            this.btnExpress.Text = "Mẫu: SQLEXPRESS";
            this.btnExpress.UseVisualStyleBackColor = false;
            this.btnExpress.Click += new System.EventHandler(this.BtnExpress_Click);
            // 
            // btnTestApply
            // 
            this.btnTestApply.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnTestApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestApply.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTestApply.ForeColor = System.Drawing.Color.White;
            this.btnTestApply.Location = new System.Drawing.Point(240, 168);
            this.btnTestApply.Name = "btnTestApply";
            this.btnTestApply.Size = new System.Drawing.Size(175, 36);
            this.btnTestApply.TabIndex = 4;
            this.btnTestApply.Text = "Kiểm tra & Áp dụng";
            this.btnTestApply.UseVisualStyleBackColor = false;
            this.btnTestApply.Click += new System.EventHandler(this.BtnTestApply_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(425, 168);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(97, 36);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // FormCauHinhCSDL
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(544, 222);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnTestApply);
            this.Controls.Add(this.btnExpress);
            this.Controls.Add(this.btnLocalDefault);
            this.Controls.Add(this.txtConnStr);
            this.Controls.Add(this.lblInfo);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCauHinhCSDL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cấu hình kết nối SQL Server";
            this.Load += new System.EventHandler(this.FormCauHinhCSDL_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.TextBox txtConnStr;
        private System.Windows.Forms.Button btnLocalDefault;
        private System.Windows.Forms.Button btnExpress;
        private System.Windows.Forms.Button btnTestApply;
        private System.Windows.Forms.Button btnClose;
    }
}
