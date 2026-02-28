using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBanHang.Forms;
using ClosedXML.Excel;
namespace QuanLyBanHang.Forms
{
    public partial class frmHoaDon : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;

            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem Chi Tiết"
            }).ToList();

            dataGridView.DataSource = hd;

        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                frmHoaDon_Load(sender, e);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
                frmHoaDon_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa loại sản phẩm", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                foreach (DataGridViewRow row in dataGridView.SelectedRows)
                {
                    // Lấy ID của từng dòng trong danh sách đang chọn
                    id = Convert.ToInt32(row.Cells["ID"].Value);

                    // Tìm và xóa trong Database
                    HoaDon? hd = context.HoaDon.Find(id);
                    if (hd != null)
                    {
                        context.HoaDon.Remove(hd);
                    }
                }

                context.SaveChanges();

                frmHoaDon_Load(sender, e);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có click vào đúng dòng dữ liệu (RowIndex >= 0) 
            // và click trúng cái cột có tên là "XemChiTiet" hay không
            if (e.RowIndex >= 0 && dataGridView.Columns[e.ColumnIndex].Name == "XemChiTiet")
            {
                // Lấy mã ID của cái hóa đơn ở dòng vừa click
                int idHoaDon = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);

                // Mở Form Chi Tiết lên và nhét cái ID đó vào
                using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(idHoaDon))
                {
                    chiTiet.ShowDialog();

                    // Load lại DataGridView sau khi xem/sửa xong và đóng Form
                    frmHoaDon_Load(sender, e);
                }
            }

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại nhập liệu
            string keyword = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên khách hàng hoặc nhân viên cần tìm:", "Tìm kiếm hóa đơn", "");

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                // Lọc dữ liệu từ Database dựa trên từ khóa
                var ketQua = context.HoaDon.Where(r => r.KhachHang.HoVaTen.Contains(keyword) ||
                                                      r.NhanVien.HoVaTen.Contains(keyword))
                                           .Select(r => new DanhSachHoaDon
                                           {
                                               ID = r.ID,
                                               NhanVienID = r.NhanVienID,
                                               HoVaTenNhanVien = r.NhanVien.HoVaTen,
                                               KhachHangID = r.KhachHangID,
                                               HoVaTenKhachHang = r.KhachHang.HoVaTen,
                                               NgayLap = r.NgayLap,
                                               GhiChuHoaDon = r.GhiChuHoaDon,
                                               TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => ct.SoLuongBan * ct.DonGiaBan),
                                               XemChiTiet = "Xem Chi Tiết"
                                           }).ToList();

                // Hiển thị kết quả lên lưới
                dataGridView.DataSource = ketQua;

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào khớp với: " + keyword, "Thông báo");
                    // Load lại toàn bộ nếu không tìm thấy (tùy chọn)
                    frmHoaDon_Load(sender, e);
                }
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            frmHoaDon_Load(sender, e);
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo hộp thoại lưu file
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "DanhSachHoaDon_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        // 2. Tạo một trang tính (Worksheet)
                        var worksheet = workbook.Worksheets.Add("HoaDon");

                        // 3. Tạo tiêu đề cột dựa trên DataGridView
                        // Chúng ta chỉ lấy các cột dữ liệu, bỏ qua cột "Xem Chi Tiết"
                        int excelCol = 1;
                        for (int i = 0; i < dataGridView.Columns.Count; i++)
                        {
                            if (dataGridView.Columns[i].Name != "XemChiTiet")
                            {
                                worksheet.Cell(1, excelCol).Value = dataGridView.Columns[i].HeaderText;
                                worksheet.Cell(1, excelCol).Style.Font.Bold = true;
                                worksheet.Cell(1, excelCol).Style.Fill.BackgroundColor = XLColor.LightGray;
                                excelCol++;
                            }
                        }

                        // 4. Đổ dữ liệu từ DataGridView vào các dòng
                        for (int r = 0; r < dataGridView.Rows.Count; r++)
                        {
                            if (dataGridView.Rows[r].IsNewRow) continue;

                            excelCol = 1;
                            for (int c = 0; c < dataGridView.Columns.Count; c++)
                            {
                                if (dataGridView.Columns[c].Name != "XemChiTiet")
                                {
                                    var value = dataGridView.Rows[r].Cells[c].Value;
                                    worksheet.Cell(r + 2, excelCol).Value = value?.ToString() ?? "";
                                    excelCol++;
                                }
                            }
                        }

                        // 5. Tự động căn chỉnh độ rộng cột cho đẹp
                        worksheet.Columns().AdjustToContents();

                        // 6. Lưu file
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

