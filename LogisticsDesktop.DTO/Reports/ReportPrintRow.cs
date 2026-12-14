namespace LogisticsDesktop.DTO.Reports;

/// <summary>Dữ liệu dạng cột để gắn vào DataSet của báo cáo RDLC dùng chung.</summary>
public sealed record ReportPrintRow(
    string Column1,
    string Column2,
    string Column3,
    string Column4,
    string Column5,
    string Column6,
    string Column7);
