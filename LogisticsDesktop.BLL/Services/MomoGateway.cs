using LogisticsDesktop.DTO.Models;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LogisticsDesktop.BLL.Services;

/// <summary>
/// Bộ gọi API MoMo đặt ở BLL để GUI không tự tạo chữ ký hoặc gọi thẳng cổng thanh toán.
/// Khóa bí mật chỉ được đọc khi người dùng bắt đầu thanh toán và không nằm trong source code.
/// </summary>
internal sealed class MomoGateway
{
    private const string CreatePath = "/v2/gateway/api/create";
    private const string QueryPath = "/v2/gateway/api/query";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly HttpClient HttpClient = new()
    {
        // Tài liệu MoMo yêu cầu timeout tối thiểu 30 giây cho hai API này.
        Timeout = TimeSpan.FromSeconds(40)
    };

    public void ValidateConfiguration() => MomoConfiguration.Load();

    public async Task<MomoCreateResult> CreateQrAsync(Payment payment, CancellationToken cancellationToken)
    {
        var configuration = MomoConfiguration.Load();
        var amount = decimal.ToInt64(payment.Amount);
        const string requestType = "captureWallet";
        const string extraData = "";
        var orderInfo = $"Thanh toan phi van chuyen don {payment.OrderCode}";

        // Chuỗi ký phải giữ nguyên thứ tự khóa mà MoMo quy định trong tài liệu.
        var signatureData =
            $"accessKey={configuration.AccessKey}&amount={amount}&extraData={extraData}" +
            $"&ipnUrl={configuration.IpnUrl}&orderId={payment.MomoOrderId}&orderInfo={orderInfo}" +
            $"&partnerCode={configuration.PartnerCode}&redirectUrl={configuration.RedirectUrl}" +
            $"&requestId={payment.RequestId}&requestType={requestType}";

        var request = new CreatePaymentRequest
        {
            PartnerCode = configuration.PartnerCode,
            RequestId = payment.RequestId,
            Amount = amount,
            OrderId = payment.MomoOrderId,
            OrderInfo = orderInfo,
            RedirectUrl = configuration.RedirectUrl,
            IpnUrl = configuration.IpnUrl,
            RequestType = requestType,
            ExtraData = extraData,
            AutoCapture = true,
            Language = "vi",
            Signature = Sign(configuration.SecretKey, signatureData)
        };

        var response = await PostAsync<CreatePaymentRequest, CreatePaymentResponse>(
            configuration, CreatePath, request, cancellationToken);

        EnsureResponseIdentity(response.PartnerCode, response.OrderId, response.RequestId,
            response.Amount, configuration.PartnerCode, payment);

        if (response.ResultCode != 0)
        {
            return new MomoCreateResult(response.ResultCode, response.Message, null, response.PayUrl);
        }

        var responseSignatureData =
            $"accessKey={configuration.AccessKey}&amount={response.Amount}&message={response.Message}" +
            $"&orderId={response.OrderId}&partnerCode={response.PartnerCode}&payUrl={response.PayUrl}" +
            $"&requestId={response.RequestId}&responseTime={response.ResponseTime}&resultCode={response.ResultCode}";
        if (!VerifySignature(configuration.SecretKey, responseSignatureData, response.Signature))
        {
            throw new InvalidOperationException("Chữ ký phản hồi tạo mã MoMo không hợp lệ; chưa ghi nhận thanh toán.");
        }

        if (string.IsNullOrWhiteSpace(response.QrCodeUrl))
        {
            throw new InvalidOperationException(
                "MoMo không trả về dữ liệu QR. Hãy kiểm tra quyền sử dụng QR của tài khoản MoMo và cấu hình Sandbox.");
        }

        return new MomoCreateResult(response.ResultCode, response.Message,
            response.QrCodeUrl, response.PayUrl);
    }

    public async Task<MomoQueryResult> QueryAsync(Payment payment, CancellationToken cancellationToken)
    {
        var configuration = MomoConfiguration.Load();
        var queryRequestId = Guid.NewGuid().ToString("N");
        var signatureData =
            $"accessKey={configuration.AccessKey}&orderId={payment.MomoOrderId}" +
            $"&partnerCode={configuration.PartnerCode}&requestId={queryRequestId}";
        var request = new QueryPaymentRequest
        {
            PartnerCode = configuration.PartnerCode,
            RequestId = queryRequestId,
            OrderId = payment.MomoOrderId,
            Language = "vi",
            Signature = Sign(configuration.SecretKey, signatureData)
        };

        var response = await PostAsync<QueryPaymentRequest, QueryPaymentResponse>(
            configuration, QueryPath, request, cancellationToken);

        // API truy vấn dùng chữ ký cho request. Đối chiếu danh tính và số tiền phản hồi để tránh
        // áp dụng kết quả cho một giao dịch/đơn hàng khác.
        if (!string.Equals(response.PartnerCode, configuration.PartnerCode, StringComparison.Ordinal)
            || !string.Equals(response.OrderId, payment.MomoOrderId, StringComparison.Ordinal)
            || !string.Equals(response.RequestId, queryRequestId, StringComparison.Ordinal)
            || response.Amount != decimal.ToInt64(payment.Amount))
        {
            throw new InvalidOperationException("Phản hồi truy vấn MoMo không khớp đơn hàng hoặc số tiền đang kiểm tra.");
        }

        return new MomoQueryResult(response.ResultCode, response.Message,
            response.TransactionId is > 0
                ? response.TransactionId.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : null);
    }

    private static async Task<TResponse> PostAsync<TRequest, TResponse>(
        MomoConfiguration configuration,
        string path,
        TRequest request,
        CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(request, JsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "UTF-8" };
        using var response = await HttpClient.PostAsync(
            new Uri(configuration.ApiBaseUrl, path), content, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"MoMo trả về HTTP {(int)response.StatusCode}. Vui lòng kiểm tra lại kết nối hoặc thử lại sau.",
                null, response.StatusCode);
        }

        try
        {
            return JsonSerializer.Deserialize<TResponse>(responseBody, JsonOptions)
                   ?? throw new InvalidOperationException("MoMo trả về nội dung rỗng.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException("Không đọc được phản hồi JSON từ MoMo.", exception);
        }
    }

    private static void EnsureResponseIdentity(
        string partnerCode,
        string orderId,
        string requestId,
        long amount,
        string expectedPartnerCode,
        Payment payment)
    {
        if (!string.Equals(partnerCode, expectedPartnerCode, StringComparison.Ordinal)
            || !string.Equals(orderId, payment.MomoOrderId, StringComparison.Ordinal)
            || !string.Equals(requestId, payment.RequestId, StringComparison.Ordinal)
            || amount != decimal.ToInt64(payment.Amount))
        {
            throw new InvalidOperationException("Phản hồi tạo giao dịch MoMo không khớp yêu cầu đã gửi.");
        }
    }

    private static string Sign(string secretKey, string data)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(data))).ToLowerInvariant();
    }

    private static bool VerifySignature(string secretKey, string data, string signature)
    {
        try
        {
            var expected = Convert.FromHexString(Sign(secretKey, data));
            var actual = Convert.FromHexString(signature);
            return expected.Length == actual.Length && CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private sealed record MomoConfiguration(
        string PartnerCode,
        string AccessKey,
        string SecretKey,
        Uri ApiBaseUrl,
        string RedirectUrl,
        string IpnUrl)
    {
        public static MomoConfiguration Load()
        {
            var partnerCode = Required("MOMO_PARTNER_CODE");
            var accessKey = Required("MOMO_ACCESS_KEY");
            var secretKey = Required("MOMO_SECRET_KEY");
            var baseUrlText = Environment.GetEnvironmentVariable("MOMO_API_BASE_URL");
            if (string.IsNullOrWhiteSpace(baseUrlText))
            {
                baseUrlText = "https://test-payment.momo.vn";
            }

            if (!Uri.TryCreate(baseUrlText, UriKind.Absolute, out var baseUrl)
                || baseUrl.Scheme != Uri.UriSchemeHttps
                || baseUrl.AbsolutePath != "/"
                || baseUrl.Query.Length > 0
                || baseUrl.Fragment.Length > 0
                || baseUrl.Host is not ("test-payment.momo.vn" or "payment.momo.vn"))
            {
                throw new InvalidOperationException(
                    "MOMO_API_BASE_URL phải là https://test-payment.momo.vn (Sandbox) hoặc https://payment.momo.vn (Production).");
            }

            return new MomoConfiguration(
                partnerCode,
                accessKey,
                secretKey,
                baseUrl,
                Environment.GetEnvironmentVariable("MOMO_REDIRECT_URL")?.Trim() ?? string.Empty,
                Environment.GetEnvironmentVariable("MOMO_IPN_URL")?.Trim() ?? string.Empty);
        }

        private static string Required(string name)
        {
            var value = Environment.GetEnvironmentVariable(name)?.Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"Thiếu biến môi trường {name}. Hãy cấu hình thông tin MoMo Sandbox trước khi tạo mã QR.");
            }

            return value;
        }
    }

    private sealed class CreatePaymentRequest
    {
        [JsonPropertyName("partnerCode")] public string PartnerCode { get; init; } = string.Empty;
        [JsonPropertyName("requestId")] public string RequestId { get; init; } = string.Empty;
        [JsonPropertyName("amount")] public long Amount { get; init; }
        [JsonPropertyName("orderId")] public string OrderId { get; init; } = string.Empty;
        [JsonPropertyName("orderInfo")] public string OrderInfo { get; init; } = string.Empty;
        [JsonPropertyName("redirectUrl")] public string RedirectUrl { get; init; } = string.Empty;
        [JsonPropertyName("ipnUrl")] public string IpnUrl { get; init; } = string.Empty;
        [JsonPropertyName("requestType")] public string RequestType { get; init; } = string.Empty;
        [JsonPropertyName("extraData")] public string ExtraData { get; init; } = string.Empty;
        [JsonPropertyName("autoCapture")] public bool AutoCapture { get; init; }
        [JsonPropertyName("lang")] public string Language { get; init; } = string.Empty;
        [JsonPropertyName("signature")] public string Signature { get; init; } = string.Empty;
    }

    private sealed class CreatePaymentResponse
    {
        [JsonPropertyName("partnerCode")] public string PartnerCode { get; init; } = string.Empty;
        [JsonPropertyName("requestId")] public string RequestId { get; init; } = string.Empty;
        [JsonPropertyName("orderId")] public string OrderId { get; init; } = string.Empty;
        [JsonPropertyName("amount")] public long Amount { get; init; }
        [JsonPropertyName("responseTime")] public long ResponseTime { get; init; }
        [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;
        [JsonRequired, JsonPropertyName("resultCode")] public int ResultCode { get; init; }
        [JsonPropertyName("payUrl")] public string? PayUrl { get; init; }
        [JsonPropertyName("qrCodeUrl")] public string? QrCodeUrl { get; init; }
        [JsonPropertyName("signature")] public string Signature { get; init; } = string.Empty;
    }

    private sealed class QueryPaymentRequest
    {
        [JsonPropertyName("partnerCode")] public string PartnerCode { get; init; } = string.Empty;
        [JsonPropertyName("requestId")] public string RequestId { get; init; } = string.Empty;
        [JsonPropertyName("orderId")] public string OrderId { get; init; } = string.Empty;
        [JsonPropertyName("lang")] public string Language { get; init; } = string.Empty;
        [JsonPropertyName("signature")] public string Signature { get; init; } = string.Empty;
    }

    private sealed class QueryPaymentResponse
    {
        [JsonPropertyName("partnerCode")] public string PartnerCode { get; init; } = string.Empty;
        [JsonPropertyName("requestId")] public string RequestId { get; init; } = string.Empty;
        [JsonPropertyName("orderId")] public string OrderId { get; init; } = string.Empty;
        [JsonPropertyName("amount")] public long Amount { get; init; }
        [JsonPropertyName("transId")] public long? TransactionId { get; init; }
        [JsonRequired, JsonPropertyName("resultCode")] public int ResultCode { get; init; }
        [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;
    }
}

internal sealed record MomoCreateResult(int ResultCode, string Message, string? QrPayload, string? PayUrl);

internal sealed record MomoQueryResult(int ResultCode, string Message, string? TransactionId);
