using System;
using System.Drawing;
using System.Windows.Forms;
using CuahangNongduoc.BusinessObject;

namespace CuahangNongduoc
{
    public partial class frmThongtinCuahang : Form
    {
        private readonly ComboBox cmbXuatKho = new ComboBox();
        private readonly ComboBox cmbGiaXuat = new ComboBox();

        public frmThongtinCuahang()
        {
            InitializeComponent();
            KhoiTaoCauHinhKho();
        }

        // Trước: đặt tọa độ cứng dễ đè control/lệch DPI và add thẳng vào this.Controls
        // Sau: đặt theo vị trí tương đối của txtDiaChi và add vào đúng container chứa txtDiaChi
        private void KhoiTaoCauHinhKho()
        {
            Control container = txtDiaChi.Parent ?? this;
            int stepY = Math.Max(28, txtDiaChi.Height + 8);
            int labelX = 26;
            int inputX = txtDiaChi.Left;
            int inputWidth = txtDiaChi.Width;
            int y1 = txtDiaChi.Bottom + 10;
            int y2 = y1 + stepY;

            Label lblXuatKho = TaoNhan("Xuất kho:", new Point(labelX, y1 + 3));
            CauHinhComboBox(cmbXuatKho, new Point(inputX, y1), inputWidth,
                new object[] { "FIFO (theo HSD)", "Chỉ định lô" }, txtDiaChi.TabIndex + 1);

            Label lblGiaXuat = TaoNhan("Giá xuất:", new Point(labelX, y2 + 3));
            CauHinhComboBox(cmbGiaXuat, new Point(inputX, y2), inputWidth,
                new object[] { "Bình quân gia quyền (BQGQ)", "FIFO" }, txtDiaChi.TabIndex + 2);

            container.Controls.Add(lblXuatKho);
            container.Controls.Add(cmbXuatKho);
            container.Controls.Add(lblGiaXuat);
            container.Controls.Add(cmbGiaXuat);

            if (container != this && container.Bottom <= y2 + cmbGiaXuat.Height + 12)
            {
                container.Height = y2 + cmbGiaXuat.Height + 16;
            }

            int minButtonTop = (container == this ? y2 + cmbGiaXuat.Height + 16 : container.Bottom + 12);
            if (this.btnOK.Top < minButtonTop)
            {
                int delta = minButtonTop - this.btnOK.Top;
                foreach (Control c in this.Controls)
                {
                    if (c is Button && c.Top >= this.btnOK.Top - 5)
                    {
                        c.Top += delta;
                    }
                }
            }

            int minFormHeight = this.btnOK.Bottom + 16;
            if (this.ClientSize.Height < minFormHeight)
            {
                this.ClientSize = new Size(this.ClientSize.Width, minFormHeight);
            }
        }

        private Label TaoNhan(string text, Point location)
        {
            Label lbl = new Label();
            lbl.AutoSize = true;
            lbl.Location = location;
            lbl.Text = text;
            return lbl;
        }

        private void CauHinhComboBox(ComboBox cmb, Point location, int width, object[] items, int tabIndex)
        {
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Location = location;
            cmb.Size = new Size(width, 21);
            cmb.TabIndex = tabIndex;
            cmb.Items.Clear();
            cmb.Items.AddRange(items);
        }

        private void frmThongtinCuahang_Load(object sender, EventArgs e)
        {
            CuaHang ch = ThamSo.LayCuaHang();
            if (ch != null)
            {
                txtTenCuaHang.Text = ch.TenCuaHang ?? "";
                txtDienThoai.Text = ch.DienThoai ?? "";
                txtDiaChi.Text = ch.DiaChi ?? "";
            }

            string ppXuat = (CauHinhKho.LayPpXuatKho() ?? "").Trim();
            string ppGia = (CauHinhKho.LayPpGiaXuat() ?? "").Trim();

            cmbXuatKho.SelectedIndex = string.Equals(ppXuat, "CHI_DINH", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            cmbGiaXuat.SelectedIndex = string.Equals(ppGia, "FIFO", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenCuaHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên cửa hàng!", "Thông tin cửa hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenCuaHang.Focus();
                return;
            }

            try
            {
                PhuongPhapXuatKho xuatKho = (cmbXuatKho.SelectedIndex == 1)
                    ? PhuongPhapXuatKho.ChiDinh
                    : PhuongPhapXuatKho.FIFO;
                PhuongPhapGiaXuat giaXuat = (cmbGiaXuat.SelectedIndex == 1)
                    ? PhuongPhapGiaXuat.FIFO
                    : PhuongPhapGiaXuat.BQGQ;

                ThamSo.GanCuaHang(
                    txtTenCuaHang.Text.Trim(),
                    txtDiaChi.Text.Trim(),
                    txtDienThoai.Text.Trim(),
                    xuatKho,
                    giaXuat);

                MessageBox.Show("Đã lưu cấu hình cửa hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu cấu hình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}