using System;
using System.Windows.Forms;

namespace LogisticsDesktop.GUI.Forms
{
    /// <summary>
    /// TASK 03 - Giao diện quản lý khách hàng (GUI Layer).
    /// Form chỉ xử lý sự kiện giao diện cơ bản, CHƯA kết nối CSDL và KHÔNG viết SQL.
    /// Khi có tầng BLL (CustomerBLL), thay các đoạn thao tác trực tiếp trên
    /// dgvCustomers bằng lời gọi BLL (đã đánh dấu bằng TODO).
    /// </summary>
    public partial class FrmCustomer : Form
    {
        // Chỉ số cột trong dgvCustomers (khớp thứ tự cột trong Designer)
        private const int COL_ID = 0;
        private const int COL_NAME = 1;
        private const int COL_PHONE = 2;
        private const int COL_EMAIL = 3;
        private const int COL_ADDRESS = 4;

        public FrmCustomer()
        {
            InitializeComponent();
        }

        // ===================== LOAD FORM =====================
        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            // TODO: thay bằng dgvCustomers.DataSource = customerBLL.GetAll();
            // Dữ liệu mẫu để xem giao diện (không phải dữ liệu thật)
            dgvCustomers.Rows.Clear();
            dgvCustomers.Rows.Add("KH001", "Nguyễn Văn An", "0901234567", "an.nguyen@gmail.com", "12 Lê Lợi, Q.1, TP.HCM");
            dgvCustomers.Rows.Add("KH002", "Trần Thị Bình", "0912345678", "binh.tran@gmail.com", "45 Hai Bà Trưng, Q.3, TP.HCM");
            dgvCustomers.Rows.Add("KH003", "Lê Hoàng Cường", "0987654321", "cuong.le@gmail.com", "78 Nguyễn Huệ, Q.1, TP.HCM");

            ClearInputs();
        }

        // ===================== THÊM =====================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            if (FindRowIndexById(txtCustomerId.Text.Trim()) >= 0)
            {
                MessageBox.Show("Mã khách hàng đã tồn tại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerId.Focus();
                return;
            }

            // TODO: gọi customerBLL.Add(...) rồi nạp lại lưới
            dgvCustomers.Rows.Add(
                txtCustomerId.Text.Trim(),
                txtFullName.Text.Trim(),
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim(),
                txtAddress.Text.Trim());

            MessageBox.Show("Thêm khách hàng thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
        }

        // ===================== SỬA =====================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs())
            {
                return;
            }

            DataGridViewRow row = dgvCustomers.CurrentRow;

            // Không cho đổi mã khách hàng khi sửa
            if (GetCellText(row, COL_ID) != txtCustomerId.Text.Trim())
            {
                MessageBox.Show("Không được thay đổi mã khách hàng khi sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerId.Text = GetCellText(row, COL_ID);
                return;
            }

            // TODO: gọi customerBLL.Update(...) rồi nạp lại lưới
            row.Cells[COL_NAME].Value = txtFullName.Text.Trim();
            row.Cells[COL_PHONE].Value = txtPhone.Text.Trim();
            row.Cells[COL_EMAIL].Value = txtEmail.Text.Trim();
            row.Cells[COL_ADDRESS].Value = txtAddress.Text.Trim();

            MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== XÓA =====================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // TODO: gọi customerBLL.Delete(id) rồi nạp lại lưới
                dgvCustomers.Rows.RemoveAt(dgvCustomers.CurrentRow.Index);
                ClearInputs();
            }
        }

        // ===================== TÌM KIẾM =====================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            // Bỏ dòng hiện hành để có thể ẩn dòng (DataGridView không cho ẩn dòng đang chọn)
            dgvCustomers.CurrentCell = null;

            // TODO: thay bằng customerBLL.Search(keyword)
            for (int i = 0; i < dgvCustomers.Rows.Count; i++)
            {
                DataGridViewRow row = dgvCustomers.Rows[i];
                bool isMatch = keyword.Length == 0;

                if (!isMatch)
                {
                    for (int c = 0; c < dgvCustomers.Columns.Count; c++)
                    {
                        string cellText = GetCellText(row, c).ToLower();
                        if (cellText.Contains(keyword))
                        {
                            isMatch = true;
                            break;
                        }
                    }
                }

                row.Visible = isMatch;
            }
        }

        // ===================== LÀM MỚI =====================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            // Hiện lại tất cả các dòng đã bị ẩn khi tìm kiếm
            for (int i = 0; i < dgvCustomers.Rows.Count; i++)
            {
                dgvCustomers.Rows[i].Visible = true;
            }

            dgvCustomers.ClearSelection();
            ClearInputs();
        }

        // ===================== CHỌN DÒNG TRÊN LƯỚI =====================
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtCustomerId.Text = GetCellText(row, COL_ID);
            txtFullName.Text = GetCellText(row, COL_NAME);
            txtPhone.Text = GetCellText(row, COL_PHONE);
            txtEmail.Text = GetCellText(row, COL_EMAIL);
            txtAddress.Text = GetCellText(row, COL_ADDRESS);

            // Đang sửa: khóa ô Mã KH
            txtCustomerId.ReadOnly = true;
        }

        // ===================== HÀM HỖ TRỢ =====================
        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtCustomerId.ReadOnly = false;
            txtCustomerId.Focus();
        }

        private string GetCellText(DataGridViewRow row, int columnIndex)
        {
            object? value = row.Cells[columnIndex].Value;
            if (value == null)
            {
                return string.Empty;
            }
            return value.ToString() ?? string.Empty;
        }

        private int FindRowIndexById(string customerId)
        {
            for (int i = 0; i < dgvCustomers.Rows.Count; i++)
            {
                if (string.Equals(GetCellText(dgvCustomers.Rows[i], COL_ID), customerId,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Kiểm tra dữ liệu nhập cơ bản ở tầng giao diện.
        /// (Kiểm tra nghiệp vụ sâu hơn sẽ nằm ở tầng BLL.)
        /// </summary>
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerId.Text))
            {
                ShowInputError("Vui lòng nhập mã khách hàng!", txtCustomerId);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                ShowInputError("Vui lòng nhập họ tên!", txtFullName);
                return false;
            }

            string phone = txtPhone.Text.Trim();
            if (phone.Length < 9 || phone.Length > 11 || !IsAllDigits(phone))
            {
                ShowInputError("Số điện thoại phải gồm 9-11 chữ số!", txtPhone);
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (email.Length > 0 && !IsValidEmail(email))
            {
                ShowInputError("Email không hợp lệ!", txtEmail);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                ShowInputError("Vui lòng nhập địa chỉ!", txtAddress);
                return false;
            }

            return true;
        }

        private void ShowInputError(string message, Control control)
        {
            MessageBox.Show(message, "Dữ liệu không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private bool IsAllDigits(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]))
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsValidEmail(string email)
        {
            int at = email.IndexOf('@');
            int dot = email.LastIndexOf('.');
            return at > 0 && dot > at + 1 && dot < email.Length - 1 && email.IndexOf(' ') < 0;
        }
    }
}
