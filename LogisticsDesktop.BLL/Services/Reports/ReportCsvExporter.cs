using System.Text;

namespace LogisticsDesktop.BLL.Services;

public static class ReportCsvExporter
{
    /// <summary>Ghi các dòng báo cáo thành CSV UTF-8 với giá trị được escape.</summary>
    public static void Save(string path, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Đường dẫn không được để trống.", nameof(path));
        if (headers is null) throw new ArgumentNullException(nameof(headers));
        if (rows is null) throw new ArgumentNullException(nameof(rows));

        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", headers.Select(Escape)));
        foreach (var row in rows)
        {
            csv.AppendLine(string.Join(",", row.Select(Escape)));
        }

        File.WriteAllText(path, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string value) => $"\"{(value ?? string.Empty).Replace("\"", "\"\"")}\"";
}
