using LogisticsDesktop.DTO.Models;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LogisticsDesktop.BLL.Services;

internal sealed partial class MomoGateway
{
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
