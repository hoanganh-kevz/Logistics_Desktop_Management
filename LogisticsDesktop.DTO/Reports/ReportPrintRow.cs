namespace LogisticsDesktop.DTO.Reports;

/// <summary>Một dòng dữ liệu đã định dạng để hiển thị trong báo cáo RDLC.</summary>
public sealed record ReportPrintRow(
    string Column1,
    string Column2,
    string Column3,
    string Column4,
    string Column5,
    string Column6,
    string Column7,
    string Column8 = "");
