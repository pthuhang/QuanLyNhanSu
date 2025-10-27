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
    public partial class FormQLCong : Form
    {
        public FormQLCong()
        {
            InitializeComponent();
        }

        private void FormQLCong_Load(object sender, EventArgs e)
        {
            StyleButton(btnLoaiCong);
            StyleButton(btnPhuCap);
            StyleButton(btnTangCa);
            StyleButton(btnBangCong);
        }
    }
}
