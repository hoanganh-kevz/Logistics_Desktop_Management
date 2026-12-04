using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using QRCoder;
using System.Diagnostics;

namespace LogisticsDesktop.GUI.Forms;

/// <summary>Hiển thị QR MoMo và cho phép người dùng hỏi MoMo về trạng thái giao dịch.</summary>
public partial class FrmPayment : Form
{
    private readonly IPaymentService? _paymentService;
    private Payment? _payment;

    /// <summary>Constructor không tham số để Visual Studio mở form trong Windows Forms Designer.</summary>
    public FrmPayment()
    {
        InitializeComponent();
    }

    public FrmPayment(IPaymentService paymentService, Payment payment)
        : this()
    {
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _payment = payment ?? throw new ArgumentNullException(nameof(payment));
        DisplayPayment();
    }

    private async void btnKiemTra_Click(object? sender, EventArgs e)
    {
        if (_paymentService is null || _payment is null)
        {
            return;
        }

        btnKiemTra.Enabled = false;
        lblTrangThai.Text = "Đang kiểm tra với MoMo...";
        try
        {
            _payment = await _paymentService.RefreshStatusAsync(_payment.OrderId);
            DisplayPayment();
        }
        catch (Exception exception)
        {
            lblTrangThai.Text = "Chưa kiểm tra được trạng thái.";
            MessageBox.Show(exception.Message, "Kiểm tra thanh toán",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnKiemTra.Enabled = true;
        }
    }

    private void btnMoTrangThanhToan_Click(object? sender, EventArgs e)
    {
        if (Uri.TryCreate(_payment?.PayUrl, UriKind.Absolute, out var paymentUri)
            && paymentUri.Scheme == Uri.UriSchemeHttps)
        {
            Process.Start(new ProcessStartInfo(paymentUri.AbsoluteUri) { UseShellExecute = true });
        }
    }

    private void DisplayPayment()
    {
        if (_payment is null)
        {
            return;
        }

        lblMaDon.Text = $"Đơn hàng: {_payment.OrderCode}";
        lblSoTien.Text = $"Phí vận chuyển: {_payment.Amount:N0} VNĐ";
        lblTrangThai.Text = _payment.Status switch
        {
            PaymentStatus.Unpaid => "Chưa có giao dịch thanh toán.",
            PaymentStatus.Pending => "Đang chờ thanh toán. Sau khi quét QR, bấm Kiểm tra thanh toán.",
            PaymentStatus.Paid => "Đã thanh toán thành công qua MoMo.",
            PaymentStatus.Failed => $"Giao dịch thất bại (mã MoMo: {_payment.ResultCode?.ToString() ?? "không rõ"}).",
            _ => "Không xác định được trạng thái thanh toán."
        };
        lblTrangThai.ForeColor = _payment.Status switch
        {
            PaymentStatus.Paid => Color.ForestGreen,
            PaymentStatus.Failed => Color.Firebrick,
            _ => Color.FromArgb(31, 58, 95)
        };

        btnMoTrangThanhToan.Enabled = !string.IsNullOrWhiteSpace(_payment.PayUrl);
        btnKiemTra.Enabled = _payment.Status == PaymentStatus.Pending;

        // QrCodeUrl từ MoMo là payload EMV chứ không phải URL ảnh; thư viện QRCoder tạo PNG tại máy.
        if (!string.IsNullOrWhiteSpace(_payment.QrPayload))
        {
            using var generator = new QRCodeGenerator();
            using var qrData = generator.CreateQrCode(_payment.QrPayload, QRCodeGenerator.ECCLevel.Q);
            var pngBytes = new PngByteQRCode(qrData).GetGraphic(pixelsPerModule: 8);
            using var stream = new MemoryStream(pngBytes);
            using var decodedImage = Image.FromStream(stream);
            var oldImage = picQr.Image;
            picQr.Image = new Bitmap(decodedImage);
            oldImage?.Dispose();
            picQr.Visible = true;
        }
        else
        {
            picQr.Image?.Dispose();
            picQr.Image = null;
            picQr.Visible = false;
        }
    }
}
