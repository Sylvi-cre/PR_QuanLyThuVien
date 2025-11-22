using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmMain : Form
    {
        private Button currentButton;
        public frmMain()
        {
            InitializeComponent();
            ResetButton(btnDocGia);
            ResetButton(btnMuonTra);
            ResetButton(btnQuanLy);
            ResetButton(btnThongKe);
            ResetButton(btnLogout);
            ResetButton(btnMenu);

        }

        private void Stylebutton(Button btn)
        {
            btn.ForeColor = Color.White;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(92, 219, 149);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 56, 107);
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
        public void loadForm(object Form)
        {
                if (this.pnlMain.Controls.Count > 0)
                    this.pnlMain.Controls.RemoveAt(0);
                Form f = Form as Form;
                f.TopLevel = false;
                f.Dock = DockStyle.Fill;
                this.pnlMain.Controls.Add(f);
                this.pnlMain.Tag = f;
                f.Show();
        }

        private void btnQuanLy_Click(object sender, EventArgs e)
        {
            loadForm(new frmQuanLySach());
            ActivateButton(sender);
        }

        private void btnMuonTra_Click(object sender, EventArgs e)
        {
            loadForm(new frmMuonTra());
            ActivateButton(sender);
        }

        private void btnNghiepVu_Click(object sender, EventArgs e)
        {
            loadForm(new frmDocGia());
            ActivateButton(sender);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            loadForm(new frmThongKe());
            ActivateButton(sender);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }

        private void ResetButton(Button btn)
        {
            if (btn == null) return;

            btn.BackColor = Color.Transparent; // Nền trong suốt
            btn.ForeColor = Color.White;       // Chữ trắng
            btn.FlatAppearance.BorderSize = 0;

            // Khi di chuột vào thì hơi sáng lên một chút cho đẹp
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }
        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                // 1. Nếu có nút cũ đang chọn, thì reset nó về trong suốt
                if (currentButton != (Button)btnSender)
                {
                    ResetButton(currentButton);
                }

                // 2. Tô màu cho nút mới được bấm
                currentButton = (Button)btnSender;
                currentButton.BackColor = Color.FromArgb(40, 255, 255, 255); ; // Màu tím hồng
                currentButton.ForeColor = Color.White;
                // Tắt hiệu ứng hover khi đang chọn
                currentButton.FlatAppearance.MouseOverBackColor = currentButton.BackColor;
            }
        }
        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
            // 1. Định nghĩa màu bắt đầu và kết thúc
            Color colorTop = ColorTranslator.FromHtml("#00A8C5"); // Xanh Teal
            Color colorBottom = ColorTranslator.FromHtml("#6A057F"); // Tím đậm

            // 2. Tạo bút vẽ Gradient (LinearGradientBrush)
            // Vẽ từ trên xuống dưới (LinearGradientMode.Vertical)
            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                this.pnlMenu.ClientRectangle, // Vùng vẽ bằng kích thước Panel
                colorTop,
                colorBottom,
                LinearGradientMode.Vertical))
            {
                // 3. Tiến hành tô màu lên Panel
                e.Graphics.FillRectangle(gradientBrush, this.pnlMenu.ClientRectangle);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }
    }

       
    
}
