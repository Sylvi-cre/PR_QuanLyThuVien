using DTO;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace GUI
{
    public partial class frmLogin : Form
    {
        TaiKhoan tk = new TaiKhoan();
        TaikhoanBLL TKBLL = new BLL.TaikhoanBLL();
        public frmLogin()
        {
            InitializeComponent();
        }

        private void clearTextBox()
        {
            txtUserName.Clear();
            txtPassWord.Clear();
            txtHotenDK.Clear();
            txtPass.Clear();
            txtPass2.Clear();
            txtUserDK.Clear();
        }
        private void lblRegister_Click(object sender, EventArgs e)
        {
            pnlLogin.Visible = false;
            pnlRegister.Visible = true;
            this.clearTextBox();
            txtUserDK.Focus();
        }

        private void lblLogin_Click(object sender, EventArgs e)
        {
            pnlLogin.Visible = true;
            pnlRegister.Visible = false;
            this.clearTextBox();
            txtUserName.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            tk.sTenDangNhap = txtUserName.Text;
            tk.sMatkau = txtPassWord.Text;
            switch (TKBLL.CheckLoginBLL(tk))
            {
                case "user_trong":
                    MessageBox.Show("Tài khoản không được để trống!","Lỗi",
                        MessageBoxButtons.OK,MessageBoxIcon.Error);
                    return;
                case "MatKhau_trong":
                    MessageBox.Show("Mật khẩu không được để trống!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                case "Tài khoản hoặc mật khẩu không chính xác!":
                    MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }
            MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPass.Checked)
            {
                txtPassWord.UseSystemPasswordChar = false;
                txtPassWord.PasswordChar = '\0';
            }
            else
            {
                txtPassWord.UseSystemPasswordChar = true;
            }
        }

        private void chkShowDK_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowDK.Checked)
            {
                txtPass.UseSystemPasswordChar = false;
                txtPass.PasswordChar = '\0';
                txtPass2.UseSystemPasswordChar = false;
                txtPass2.PasswordChar = '\0';
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
                txtPass2.UseSystemPasswordChar = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if(txtUserDK.Text == "")
            {
                MessageBox.Show("Tài khoản không được để trống!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(txtPass.Text == "" || txtPass2.Text =="")
            {
                MessageBox.Show("Mật khẩu không được để trống!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(txtHotenDK.Text == "")
            {
                MessageBox.Show("Họ tên không được để trống!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(txtPass.Text != txtPass2.Text)
            {
                MessageBox.Show("Mật khẩu không trùng khớp!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TaiKhoan tkMoi = new TaiKhoan();
            tkMoi.sTenDangNhap = txtUserDK.Text;
            tkMoi.sMatkau = txtPass.Text; // Nên mã hóa mật khẩu ở đây nếu cần
            tkMoi.sHoten = txtHotenDK.Text;
            string ketQua = TKBLL.RegisterBLL(tkMoi);
            switch (ketQua)
            {
                case "TaiKhoan_TonTai":
                    MessageBox.Show("Tài khoản này đã tồn tại! Vui lòng chọn tên khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUserDK.Focus();
                    break;
                case "ThanhCong":
                    MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập ngay.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblLogin_Click(sender, e);
                    break;
                case "ThatBai":
                    MessageBox.Show("Đăng ký thất bại do lỗi hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                default:
                    MessageBox.Show("Lỗi không xác định!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
    }
}
