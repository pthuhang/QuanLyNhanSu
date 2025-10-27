using System.Drawing;
using System.Windows.Forms;

namespace DemoQLNhanSu.GUI
{
    partial class FormLogin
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
           private void InitializeComponent()
            {
                this.panel2 = new System.Windows.Forms.Panel();
                this.panel1 = new System.Windows.Forms.Panel();
                this.panel7 = new System.Windows.Forms.Panel();
                this.lblThongBao = new System.Windows.Forms.Label();
                this.btnDangNhap = new System.Windows.Forms.Button();
                this.chbHienMK = new System.Windows.Forms.CheckBox();
                this.txtMatKhau = new System.Windows.Forms.TextBox();
                this.txtTenDangNhap = new System.Windows.Forms.TextBox();
                this.label3 = new System.Windows.Forms.Label();
                this.label2 = new System.Windows.Forms.Label();
                this.label1 = new System.Windows.Forms.Label();
                this.panel4 = new System.Windows.Forms.Panel();
                this.panel6 = new System.Windows.Forms.Panel();
                this.panel7.SuspendLayout();
                this.SuspendLayout();
                // 
                // panel2
                // 
                this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
                this.panel2.Location = new System.Drawing.Point(0, 0);
                this.panel2.Name = "panel2";
                this.panel2.Size = new System.Drawing.Size(120, 450);
                this.panel2.TabIndex = 1;
                // 
                // panel1
                // 
                this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
                this.panel1.Location = new System.Drawing.Point(120, 0);
                this.panel1.Name = "panel1";
                this.panel1.Size = new System.Drawing.Size(680, 67);
                this.panel1.TabIndex = 2;
                // 
                // panel7
                // 
                this.panel7.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
                this.panel7.Controls.Add(this.lblThongBao);
                this.panel7.Controls.Add(this.btnDangNhap);
                this.panel7.Controls.Add(this.chbHienMK);
                this.panel7.Controls.Add(this.txtMatKhau);
                this.panel7.Controls.Add(this.txtTenDangNhap);
                this.panel7.Controls.Add(this.label3);
                this.panel7.Controls.Add(this.label2);
                this.panel7.Controls.Add(this.label1);
                this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
                this.panel7.Location = new System.Drawing.Point(120, 67);
                this.panel7.Name = "panel7";
                this.panel7.Size = new System.Drawing.Size(580, 309);
                this.panel7.TabIndex = 7;
                // 
                // lblThongBao
                // 
                this.lblThongBao.AutoSize = true;
                this.lblThongBao.Location = new System.Drawing.Point(320, 278);
                this.lblThongBao.Name = "lblThongBao";
                this.lblThongBao.Size = new System.Drawing.Size(0, 16);
                this.lblThongBao.TabIndex = 7;
                // 
                // btnDangNhap
                // 
                this.btnDangNhap.Location = new System.Drawing.Point(313, 229);
                this.btnDangNhap.Name = "btnDangNhap";
                this.btnDangNhap.Size = new System.Drawing.Size(95, 33);
                this.btnDangNhap.TabIndex = 6;
                this.btnDangNhap.Text = "Đăng nhâp";
                this.btnDangNhap.UseVisualStyleBackColor = true;
                //this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
                // 
                // chbHienMK
                // 
                this.chbHienMK.AutoSize = true;
                this.chbHienMK.Location = new System.Drawing.Point(313, 189);
                this.chbHienMK.Name = "chbHienMK";
                this.chbHienMK.Size = new System.Drawing.Size(114, 20);
                this.chbHienMK.TabIndex = 5;
                this.chbHienMK.Text = "Hiện mật khẩu";
                this.chbHienMK.UseVisualStyleBackColor = true;
                //this.chbHienMK.CheckedChanged += new System.EventHandler(this.chbHienMK_CheckedChanged);
                // 
                // txtMatKhau
                // 
                this.txtMatKhau.Location = new System.Drawing.Point(231, 144);
                this.txtMatKhau.Name = "txtMatKhau";
                this.txtMatKhau.Size = new System.Drawing.Size(100, 22);
                this.txtMatKhau.TabIndex = 4;
                this.txtMatKhau.UseSystemPasswordChar = true;
                // 
                // txtTenDangNhap
                // 
                this.txtTenDangNhap.Location = new System.Drawing.Point(231, 83);
                this.txtTenDangNhap.Name = "txtTenDangNhap";
                this.txtTenDangNhap.Size = new System.Drawing.Size(100, 22);
                this.txtTenDangNhap.TabIndex = 3;
                // 
                // label3
                // 
                this.label3.AutoSize = true;
                this.label3.Location = new System.Drawing.Point(75, 83);
                this.label3.Name = "label3";
                this.label3.Size = new System.Drawing.Size(101, 16);
                this.label3.TabIndex = 2;
                this.label3.Text = "Tên đăng nhập:";
                // 
                // label2
                // 
                this.label2.AutoSize = true;
                this.label2.Location = new System.Drawing.Point(75, 144);
                this.label2.Name = "label2";
                this.label2.Size = new System.Drawing.Size(64, 16);
                this.label2.TabIndex = 1;
                this.label2.Text = "Mật khẩu:";
                // 
                // label1
                // 
                this.label1.AutoSize = true;
                this.label1.Location = new System.Drawing.Point(228, 22);
                this.label1.Name = "label1";
                this.label1.Size = new System.Drawing.Size(126, 16);
                this.label1.TabIndex = 0;
                this.label1.Text = "Đăng nhập hệ thống";
                // 
                // panel4
                // 
                this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
                this.panel4.Location = new System.Drawing.Point(120, 376);
                this.panel4.Name = "panel4";
                this.panel4.Size = new System.Drawing.Size(680, 74);
                this.panel4.TabIndex = 4;
                // 
                // panel6
                // 
                this.panel6.Dock = System.Windows.Forms.DockStyle.Right;
                this.panel6.Location = new System.Drawing.Point(700, 67);
                this.panel6.Name = "panel6";
                this.panel6.Size = new System.Drawing.Size(100, 309);
                this.panel6.TabIndex = 6;
                // 
                // Form1
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(800, 450);
                this.Controls.Add(this.panel7);
                this.Controls.Add(this.panel6);
                this.Controls.Add(this.panel4);
                this.Controls.Add(this.panel1);
                this.Controls.Add(this.panel2);
                this.Name = "FormLogin";
                this.Text = "Đăng nhập";
                //this.Load += new System.EventHandler(this.Form1_Load);
                this.panel7.ResumeLayout(false);
                this.panel7.PerformLayout();
                this.ResumeLayout(false);

            }

            //#endregion

            private System.Windows.Forms.Panel panel2;
            private System.Windows.Forms.Panel panel1;
            private System.Windows.Forms.Panel panel7;
            private System.Windows.Forms.Label label1;
            private System.Windows.Forms.Label label3;
            private System.Windows.Forms.Label label2;
            private System.Windows.Forms.CheckBox chbHienMK;
            private System.Windows.Forms.TextBox txtMatKhau;
            private System.Windows.Forms.TextBox txtTenDangNhap;
            private System.Windows.Forms.Button btnDangNhap;
            private System.Windows.Forms.Panel panel4;
            private System.Windows.Forms.Panel panel6;
            private System.Windows.Forms.Label lblThongBao;
        }
    }
