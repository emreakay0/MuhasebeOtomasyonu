using FinansYonetim.Business.Models;
using FinansYonetim.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace FinansYonetim.Business.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public async Task<string> ExportCarilerExcelAsync(CancellationToken cancellationToken = default)
    {
        var cariler = await _unitOfWork.Context.Cariler.AsNoTracking()
            .Where(x => !x.IsDeleted).OrderBy(x => x.Kod).ToListAsync(cancellationToken);

        var path = GetExportPath("cariler");
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Cariler");
        sheet.Cells[1, 1].Value = "Kod";
        sheet.Cells[1, 2].Value = "Unvan";
        sheet.Cells[1, 3].Value = "Tip";
        sheet.Cells[1, 4].Value = "Borc";
        sheet.Cells[1, 5].Value = "Alacak";
        sheet.Cells[1, 6].Value = "Risk Limiti";

        var row = 2;
        foreach (var c in cariler)
        {
            sheet.Cells[row, 1].Value = c.Kod;
            sheet.Cells[row, 2].Value = c.Unvan;
            sheet.Cells[row, 3].Value = c.CariTip.ToString();
            sheet.Cells[row, 4].Value = c.BorcBakiye;
            sheet.Cells[row, 5].Value = c.AlacakBakiye;
            sheet.Cells[row, 6].Value = c.RiskLimiti;
            row++;
        }

        sheet.Cells.AutoFitColumns();
        await package.SaveAsAsync(new FileInfo(path), cancellationToken);
        return path;
    }

    public async Task<string> ExportFaturalarExcelAsync(CancellationToken cancellationToken = default)
    {
        var faturalar = await _unitOfWork.Context.Faturalar.AsNoTracking()
            .Include(x => x.Cari)
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.FaturaTarihi)
            .ToListAsync(cancellationToken);

        var path = GetExportPath("faturalar");
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Faturalar");
        sheet.Cells[1, 1].Value = "Fatura No";
        sheet.Cells[1, 2].Value = "Tarih";
        sheet.Cells[1, 3].Value = "Cari";
        sheet.Cells[1, 4].Value = "Tip";
        sheet.Cells[1, 5].Value = "Tutar";

        var row = 2;
        foreach (var f in faturalar)
        {
            sheet.Cells[row, 1].Value = f.FaturaNo;
            sheet.Cells[row, 2].Value = f.FaturaTarihi.ToString("dd.MM.yyyy");
            sheet.Cells[row, 3].Value = f.Cari.Unvan;
            sheet.Cells[row, 4].Value = f.FaturaTip.ToString();
            sheet.Cells[row, 5].Value = f.GenelToplam;
            row++;
        }

        sheet.Cells.AutoFitColumns();
        await package.SaveAsAsync(new FileInfo(path), cancellationToken);
        return path;
    }

    private static string GetExportPath(string prefix)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FinansYonetim", "Raporlar");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
}
