using System;
using System.Windows.Forms;
using QLDongHo.BUS;

namespace QLDongHo.GUI.Forms.HeThong
{
    public partial class FormDangNhap : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();

        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void BtnConfig_Click(object sender, EventArgs e)
        {
            using (var f = new FormCauHinhCSDL())
                f.ShowDialog(this);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "";
                _bus.DangNhap(txtUser.Text, txtPass.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }
    }
}
