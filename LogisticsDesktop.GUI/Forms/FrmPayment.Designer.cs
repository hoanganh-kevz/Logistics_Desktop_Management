#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmPayment
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblMaDon = null!;
    private Label lblSoTien = null!;
    private Label lblTrangThai = null!;
    private PictureBox picQr = null!;
    private Button btnKiemTra = null!;
    private Button btnMoTrangThanhToan = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            picQr?.Image?.Dispose();
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblMaDon = new Label();
        lblSoTien = new Label();
        lblTrangThai = new Label();
        picQr = new PictureBox();
        btnKiemTra = new Button();
        btnMoTrangThanhToan = new Button();
        ((System.ComponentModel.ISupportInitialize)picQr).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.BackColor = Color.FromArgb(160, 30, 90);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(20, 0, 0, 0);
        lblTitle.Size = new Size(500, 58);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "THANH TOÁN MOMO";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblMaDon
        //
        lblMaDon.AutoSize = true;
        lblMaDon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblMaDon.Location = new Point(24, 76);
        lblMaDon.Name = "lblMaDon";
        lblMaDon.Size = new Size(102, 19);
        lblMaDon.TabIndex = 1;
        lblMaDon.Text = "Đơn hàng: ...";
        //
        // lblSoTien
        //
        lblSoTien.AutoSize = true;
        lblSoTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSoTien.ForeColor = Color.FromArgb(160, 30, 90);
        lblSoTien.Location = new Point(24, 105);
        lblSoTien.Name = "lblSoTien";
        lblSoTien.Size = new Size(145, 20);
        lblSoTien.TabIndex = 2;
        lblSoTien.Text = "Phí vận chuyển: ...";
        //
        // picQr
        //
        picQr.BackColor = Color.White;
        picQr.BorderStyle = BorderStyle.FixedSingle;
        picQr.Location = new Point(100, 145);
        picQr.Name = "picQr";
        picQr.Size = new Size(300, 300);
        picQr.SizeMode = PictureBoxSizeMode.Zoom;
        picQr.TabIndex = 3;
        picQr.TabStop = false;
        //
        // lblTrangThai
        //
        lblTrangThai.Font = new Font("Segoe UI", 9F);
        lblTrangThai.Location = new Point(24, 458);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(452, 44);
        lblTrangThai.TabIndex = 4;
        lblTrangThai.Text = "Trạng thái thanh toán";
        lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnKiemTra
        //
        btnKiemTra.BackColor = Color.FromArgb(31, 120, 80);
        btnKiemTra.FlatStyle = FlatStyle.Flat;
        btnKiemTra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnKiemTra.ForeColor = Color.White;
        btnKiemTra.Location = new Point(24, 520);
        btnKiemTra.Name = "btnKiemTra";
        btnKiemTra.Size = new Size(210, 38);
        btnKiemTra.TabIndex = 5;
        btnKiemTra.Text = "Kiểm tra thanh toán";
        btnKiemTra.UseVisualStyleBackColor = false;
        btnKiemTra.Click += btnKiemTra_Click;
        //
        // btnMoTrangThanhToan
        //
        btnMoTrangThanhToan.Font = new Font("Segoe UI", 9F);
        btnMoTrangThanhToan.Location = new Point(250, 520);
        btnMoTrangThanhToan.Name = "btnMoTrangThanhToan";
        btnMoTrangThanhToan.Size = new Size(226, 38);
        btnMoTrangThanhToan.TabIndex = 6;
        btnMoTrangThanhToan.Text = "Mở trang thanh toán";
        btnMoTrangThanhToan.UseVisualStyleBackColor = true;
        btnMoTrangThanhToan.Click += btnMoTrangThanhToan_Click;
        //
        // FrmPayment
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 580);
        Controls.Add(btnMoTrangThanhToan);
        Controls.Add(btnKiemTra);
        Controls.Add(lblTrangThai);
        Controls.Add(picQr);
        Controls.Add(lblSoTien);
        Controls.Add(lblMaDon);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(500, 620);
        picQr.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnKiemTra.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnMoTrangThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        MinimizeBox = false;
        Name = "FrmPayment";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thanh toán MoMo";
        ((System.ComponentModel.ISupportInitialize)picQr).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
