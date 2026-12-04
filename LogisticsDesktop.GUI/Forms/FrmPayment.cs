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
    private bool _checking;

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
        var apiUrl = Environment.GetEnvironmentVariable("MOMO_API_BASE_URL");
        if (string.IsNullOrWhiteSpace(apiUrl)
            || (Uri.TryCreate(apiUrl, UriKind.Absolute, out var apiUri) && apiUri.Host == "test-payment.momo.vn"))
        {
            lblTitle.Text = "THANH TOÁN MOMO SANDBOX";
        }
        DisplayPayment();
    }

    private async void btnKiemTra_Click(object? sender, EventArgs e)
    {
        if (_checking || _paymentService is null || _payment?.Status != PaymentStatus.Pending)
        {
            return;
        }

        _checking = true;
        btnKiemTra.Enabled = false;
        btnMoTrangThanhToan.Enabled = false;
        lblTrangThai.Text = "Đang kiểm tra với MoMo...";
        try
        {
            _payment = await _paymentService.RefreshStatusAsync(_payment.OrderId);
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(this, "MoMo chưa phản hồi. Bạn có thể kiểm tra lại giao dịch.",
                    "Kiểm tra thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception exception)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(this, exception.Message, "Kiểm tra thanh toán",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            _checking = false;
            if (!IsDisposed)
            {
                DisplayPayment();
            }
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (_checking && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
        }
    }

    private void btnMoTrangThanhToan_Click(object? sender, EventArgs e)
    {
        if (_payment?.Status == PaymentStatus.Pending && TryGetCheckoutUri(out var paymentUri))
        {
            try
            {
                Process.Start(new ProcessStartInfo(paymentUri.AbsoluteUri) { UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                MessageBox.Show(this, "Không thể mở trình duyệt. Bạn vẫn có thể quét mã QR.",
                    "Thanh toán MoMo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private bool TryGetCheckoutUri(out Uri uri)
    {
        if (Uri.TryCreate(_payment?.PayUrl, UriKind.Absolute, out var candidate)
            && candidate.Scheme == Uri.UriSchemeHttps
            && candidate.Host is "test-payment.momo.vn" or "payment.momo.vn")
        {
            uri = candidate;
            return true;
        }

        uri = null!;
        return false;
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
            PaymentStatus.Pending when string.IsNullOrWhiteSpace(_payment.QrPayload) =>
                "Chưa nhận được QR. Bấm Kiểm tra thanh toán hoặc đóng rồi mở lại để thử cùng yêu cầu.",
            PaymentStatus.Pending => "Đang chờ thanh toán. Sau khi quét QR, bấm Kiểm tra thanh toán.",
            PaymentStatus.Paid => "Đã thanh toán thành công qua MoMo.",
            PaymentStatus.Failed when _payment.ResultCode == 1005 =>
                "Mã QR đã hết hạn. Đóng cửa sổ và chọn Thanh toán MoMo để tạo mã mới.",
            PaymentStatus.Failed =>
                $"Giao dịch thất bại (mã MoMo: {_payment.ResultCode}). Đóng cửa sổ để thử lại.",
            _ => "Không xác định được trạng thái thanh toán."
        };
        lblTrangThai.ForeColor = _payment.Status switch
        {
            PaymentStatus.Paid => Color.ForestGreen,
            PaymentStatus.Failed => Color.Firebrick,
            _ => Color.FromArgb(31, 58, 95)
        };

        var pending = _payment.Status == PaymentStatus.Pending;
        btnMoTrangThanhToan.Enabled = pending && TryGetCheckoutUri(out _);
        btnKiemTra.Enabled = pending;

        // QrCodeUrl từ MoMo là payload EMV chứ không phải URL ảnh; thư viện QRCoder tạo PNG tại máy.
        if (pending && !string.IsNullOrWhiteSpace(_payment.QrPayload))
        {
            using var generator = new QRCodeGenerator();
            using var qrData = generator.CreateQrCode(_payment.QrPayload, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrData);
            var pngBytes = qrCode.GetGraphic(pixelsPerModule: 8);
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
