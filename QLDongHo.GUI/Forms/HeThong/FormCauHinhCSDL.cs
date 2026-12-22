using System;
using System.Windows.Forms;
using QLDongHo.BUS;

namespace QLDongHo.GUI.Forms.HeThong
{
    public partial class FormCauHinhCSDL : Form
    {
        private readonly TaiKhoanBUS _bus = new TaiKhoanBUS();

        public FormCauHinhCSDL()
        {
            InitializeComponent();
        }

        private void FormCauHinhCSDL_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;
            txtConnStr.Text = _bus.GetCurrentConnectionString();
        }

        private void BtnLocalDefault_Click(object sender, EventArgs e)
        {
            txtConnStr.Text = @"Data Source=.;Initial Catalog=QLDongHo;Integrated Security=True";
        }

        private void BtnExpress_Click(object sender, EventArgs e)
        {
            txtConnStr.Text = @"Data Source=.\SQLEXPRESS;Initial Catalog=QLDongHo;Integrated Security=True";
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnTestApply_Click(object sender, EventArgs e)
        {
            string err;
            if (_bus.TestDatabaseConnection(txtConnStr.Text.Trim(), out err))
            {
                UIHelper.ShowInfo("Kết nối SQL Server thành công! Đã áp dụng chuỗi kết nối.");
                this.Close();
            }
            else
            {
                UIHelper.ShowError("Không thể kết nối CSDL:\n" + err);
            }
        }
    }
}
