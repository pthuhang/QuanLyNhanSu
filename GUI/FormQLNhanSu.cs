using demoPTTH.DAL;
using DemoQLNhanSu.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoQLNhanSu.GUI
{
    public partial class FormQLNhanSu : Form
    {
        NhanVienBLL nhanVienBLL = new NhanVienBLL();
        public FormQLNhanSu()
        {
            InitializeComponent();
        }

        private void FormQLNhanSu_Load(object sender, EventArgs e)
        {
            StyleButton(btnNhanVien);
            StyleButton(btnPhongBan);
            StyleButton(btnHopDong);
            StyleButton(btnBaoHiem);
            StyleButton(btnTrinhDo);
            StyleButton(btnKhen);
            StyleButton(btnKiLuat);
        }
        private void LoadDataNhanVien()
        {
            try
            {
                DataTable dt = nhanVienBLL.GetAllNhanVien();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu trong bảng NhanVien hoặc kết nối sai!");
                }

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }


    }
}
