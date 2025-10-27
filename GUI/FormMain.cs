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
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void ThietLapGiaoDien()
        {
            // Cài đặt style cho các nút
            CaiDatButton(btnQLNhanSu);
            CaiDatButton(btnQLCong);
            CaiDatButton(btnQLLuong);
            CaiDatButton(btnQLTaiKhoan);
        }

        private void CaiDatButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(39, 58, 115);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Height = 50;
            btn.Cursor = Cursors.Hand;

            // Hiệu ứng hover
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(58, 87, 176);
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(39, 58, 115);
            };
        }

        private void OpenChildForm(Form childForm)
        {
            // Xóa form con cũ trong panel (nếu có)
            panelView.Controls.Clear();

            // Cấu hình form con
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Thêm form con vào panel
            panelView.Controls.Add(childForm);
            panelView.Tag = childForm;

            // Hiển thị form con
            childForm.Show();
        }


        private void FormMain_Load(object sender, EventArgs e)
        {
            ThietLapGiaoDien();
        }

        private void btnQLNhanSu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLNhanSu());
        }

        private void btnQLCong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLCong());
        }

        private void btnQLLuong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLLuong());
        }

        private void btnQLTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLTaiKhoan());
        }
    }
}
