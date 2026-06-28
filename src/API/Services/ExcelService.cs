using ClosedXML.Excel;
using ConstructionManager.Shared.DTOs;

namespace ConstructionManager.API.Services;

public class ExcelService
{
    public byte[] GenerateEquipmentLogsExcel(List<EquipmentLogDto> logs, string title)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("ტექნიკა");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 7).Merge();

        var headers = new[] { "სახელი/ნომერი", "კონტრაქტორი", "ობიექტი", "შესვლა", "გასვლა", "ზეგანაკვეთური", "ხანგრძლ. (სთ)" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(2, i + 1).Value = headers[i];
            ws.Cell(2, i + 1).Style.Font.Bold = true;
            ws.Cell(2, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#4A90D9");
            ws.Cell(2, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 3;
        foreach (var log in logs)
        {
            ws.Cell(row, 1).Value = log.PlateNumber;
            ws.Cell(row, 2).Value = log.ContractorName;
            ws.Cell(row, 3).Value = log.SiteName;
            ws.Cell(row, 4).Value = log.EntryTime.ToString("dd/MM/yyyy HH:mm");
            ws.Cell(row, 5).Value = log.ExitTime?.ToString("dd/MM/yyyy HH:mm") ?? "-";
            ws.Cell(row, 6).Value = log.OvertimeHours.HasValue ? $"{log.OvertimeHours:F1}" : "-";
            ws.Cell(row, 7).Value = log.ExitTime.HasValue
                ? $"{(log.ExitTime.Value - log.EntryTime).TotalHours:F1}"
                : "-";
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.Range(2, 1, row - 1, headers.Length).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(2, 1, row - 1, headers.Length).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] GenerateAttendanceExcel(List<AttendanceLogDto> logs, string title)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("დღიურები");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 6).Merge();

        var headers = new[] { "სახელი", "პირ. ნომერი", "ობიექტი", "შემოსვლა", "გასვლა", "ნამუშ. სთ" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(2, i + 1).Value = headers[i];
            ws.Cell(2, i + 1).Style.Font.Bold = true;
            ws.Cell(2, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#27AE60");
            ws.Cell(2, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 3;
        foreach (var log in logs)
        {
            ws.Cell(row, 1).Value = log.FullName;
            ws.Cell(row, 2).Value = log.PersonalId;
            ws.Cell(row, 3).Value = log.SiteName;
            ws.Cell(row, 4).Value = log.CheckInTime.ToString("dd/MM/yyyy HH:mm");
            ws.Cell(row, 5).Value = log.CheckOutTime?.ToString("dd/MM/yyyy HH:mm") ?? "-";
            ws.Cell(row, 6).Value = log.WorkedHours.HasValue ? $"{log.WorkedHours:F1}" : "-";
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.Range(2, 1, row - 1, headers.Length).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(2, 1, row - 1, headers.Length).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] GeneratePayrollExcel(PayrollReportDto report)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("სახელფასო");

        ws.Cell(1, 1).Value = $"სახელფასო ანგარიში: {report.From:dd/MM/yyyy} – {report.To:dd/MM/yyyy}";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 9).Merge();

        var headers = new[] { "#", "სახელი გვარი", "პირ. ნომ.", "IBAN", "ლოკაცია", "სტატუსი", "ტარიფი", "სთ", "Net (₾)", "Gross (₾)" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(2, i + 1).Value = headers[i];
            ws.Cell(2, i + 1).Style.Font.Bold = true;
            ws.Cell(2, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1D3557");
            ws.Cell(2, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 3;
        foreach (var e in report.Entries)
        {
            var typeLabel = e.EmploymentType switch
            {
                EmploymentType.Hourly => "ფიზ. პირი",
                EmploymentType.IndividualEntrepreneur => "ინდ. მეწარმე",
                EmploymentType.Fixed => "ფიქსირებული",
                _ => ""
            };
            ws.Cell(row, 1).Value = row - 2;
            ws.Cell(row, 2).Value = e.FullName;
            ws.Cell(row, 3).Value = e.PersonalId;
            ws.Cell(row, 4).Value = e.Iban ?? "";
            ws.Cell(row, 5).Value = e.SiteName;
            ws.Cell(row, 6).Value = typeLabel;
            ws.Cell(row, 7).Value = (double)e.Rate;
            ws.Cell(row, 8).Value = (double)e.TotalHours;
            ws.Cell(row, 9).Value = (double)e.Net;
            ws.Cell(row, 10).Value = (double)e.Gross;

            if (row % 2 == 0)
                ws.Range(row, 1, row, 10).Style.Fill.BackgroundColor = XLColor.FromHtml("#F8F9FA");
            row++;
        }

        // Totals row
        ws.Cell(row, 8).Value = "სულ:";
        ws.Cell(row, 8).Style.Font.Bold = true;
        ws.Cell(row, 9).Value = (double)report.TotalNet;
        ws.Cell(row, 9).Style.Font.Bold = true;
        ws.Cell(row, 10).Value = (double)report.TotalGross;
        ws.Cell(row, 10).Style.Font.Bold = true;

        ws.Columns().AdjustToContents();
        ws.Range(2, 1, row, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(2, 1, row, 10).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] GenerateTripLogsExcel(List<TripLogDto> logs, string title)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("რეისები");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 6).Merge();

        var headers = new[] { "კონტრაქტორი", "სამუშაო ტიპი", "თარიღი", "რეისი", "ფასი/რეისი", "სულ" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(2, i + 1).Value = headers[i];
            ws.Cell(2, i + 1).Style.Font.Bold = true;
            ws.Cell(2, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#E67E22");
            ws.Cell(2, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 3;
        foreach (var log in logs)
        {
            ws.Cell(row, 1).Value = log.ContractorName;
            ws.Cell(row, 2).Value = log.WorkTypeName;
            ws.Cell(row, 3).Value = log.Date.ToString("dd/MM/yyyy");
            ws.Cell(row, 4).Value = log.TripCount;
            ws.Cell(row, 5).Value = log.TotalAmount / log.TripCount;
            ws.Cell(row, 6).Value = log.TotalAmount;
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.Range(2, 1, row - 1, headers.Length).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        ws.Range(2, 1, row - 1, headers.Length).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
