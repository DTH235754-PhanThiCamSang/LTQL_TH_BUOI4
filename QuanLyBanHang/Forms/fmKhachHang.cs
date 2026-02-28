using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class fmKhachHang : Form
    {
        public fmKhachHang()
        {
            InitializeComponent();
        }
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id;

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuybo.Enabled = giaTri;
            txthovaten.Enabled = giaTri;
            txtdienthoai.Enabled = giaTri;
            txtdiachi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
        }


        private void fmKhachHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<KhachHang> kh = new List<KhachHang>();
            kh = context.KhachHang.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = kh;

            txthovaten.DataBindings.Clear();
            txthovaten.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);
            txtdienthoai.DataBindings.Clear();
            txtdienthoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);
            txtdiachi.DataBindings.Clear();
            txtdiachi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            txthovaten.Clear();
            txtdienthoai.Clear();
            txtdiachi.Clear();
            txthovaten.Focus();
            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["cotID"].Value);

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa khách hàng" + txthovaten.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["cotID"].Value);
                KhachHang? kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                }
                context.SaveChanges();
                fmKhachHang_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sdt = txtdienthoai.Text.Trim();
            if (string.IsNullOrWhiteSpace(txthovaten.Text))
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            // - !sdt.All(char.IsDigit): Kiểm tra có chứa ký tự không phải số
            if (sdt.Length != 10 || !sdt.StartsWith("0") || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải là 10 số, bắt đầu từ 0 và không chứa chữ cái!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtdienthoai.Focus();
                return;
            }
            else
            {
                if (xuLyThem)
                {
                    KhachHang kh = new KhachHang();
                    kh.HoVaTen = txthovaten.Text;
                    kh.DienThoai = sdt;
                    kh.DiaChi = txtdiachi.Text;

                    context.KhachHang.Add(kh);

                    context.SaveChanges();
                }
                else
                {
                    KhachHang? kh = context.KhachHang.Find(id);
                    if (kh != null)
                    {
                        kh.HoVaTen = txthovaten.Text;
                        kh.DienThoai = sdt;
                        kh.DiaChi = txtdiachi.Text;
                        context.KhachHang.Update(kh);
                        context.SaveChanges();
                    }
                }
                fmKhachHang_Load(sender, e);

            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            fmKhachHang_Load(sender, e);
            txtdiachi.Clear();
            txtdienthoai.Clear();
            txthovaten.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            BatTatChucNang(true);
            btnLuu.Enabled = false;
            txtdiachi.Enabled = false;
            string timten = txthovaten.Text.Trim();
            string timsdt = txtdienthoai.Text.Trim();
            if (timten == "" && timsdt == "")
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // 3. Thực hiện truy vấn tìm kiếm

            var ketQua = context.KhachHang
        .Where(kh =>
            (kh.HoVaTen != null && kh.HoVaTen.Contains(timten)) ||
            (kh.DienThoai != null && kh.DienThoai.Contains(timsdt))
        )
        .ToList();

            // 4. Hiển thị kết quả lên DataGridView
            // Tạo BindingSource mới để không ảnh hưởng đến luồng dữ liệu cũ hoặc dùng lại cái cũ tùy logic
            BindingSource bindingSourceSearch = new BindingSource();
                bindingSourceSearch.DataSource = ketQua;

                // Gán lại nguồn dữ liệu
                dataGridView.DataSource = bindingSourceSearch;

                // 5.  Xóa binding cũ của các textbox để tránh lỗi binding nếu danh sách thay đổi đột ngột
                txthovaten.DataBindings.Clear();
                txtdienthoai.DataBindings.Clear();
                txtdiachi.DataBindings.Clear();

                // Bind lại dữ liệu theo danh sách tìm được (để khi click vào dòng trong grid, textbox nhảy theo)
                txthovaten.DataBindings.Add("Text", bindingSourceSearch, "HoVaTen", false, DataSourceUpdateMode.Never);
                txtdienthoai.DataBindings.Add("Text", bindingSourceSearch, "DienThoai", false, DataSourceUpdateMode.Never);
                txtdiachi.DataBindings.Add("Text", bindingSourceSearch, "DiaChi", false, DataSourceUpdateMode.Never);
            }
        


    }
}

