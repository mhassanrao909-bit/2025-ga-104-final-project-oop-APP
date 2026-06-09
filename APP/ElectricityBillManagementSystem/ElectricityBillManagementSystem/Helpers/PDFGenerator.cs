using System;
using System.Collections.Generic;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Helpers
{
    // generates pdf reports
    public class PDFGenerator
    {
        private readonly Font _titleFont;
        private readonly Font _headerFont;
        private readonly Font _normalFont;
        private readonly Font _smallFont;
        private readonly BaseColor _primaryColor;
        private readonly BaseColor _headerBgColor;
        public PDFGenerator()
        {
            _primaryColor = new BaseColor(27, 42, 74);
            _headerBgColor = new BaseColor(46, 134, 171);
            _titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, _primaryColor);
            _headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
            _normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.BLACK);
            _smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, BaseColor.GRAY);
        }
        public void GenerateBillReport(List<ElectricityBill> bills, string filePath, string title)
        {
            Document doc = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();
                AddTitle(doc, title);
                AddParagraph(doc, $"Generated on: {DateTime.Now:dd MMMM yyyy, hh:mm tt}");
                AddParagraph(doc, $"Total Bills: {bills.Count}");
                doc.Add(new Paragraph(" "));
                PdfPTable table = new PdfPTable(8);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 1f, 2f, 1.5f, 1.2f, 1.2f, 1.2f, 1.5f, 1f });
                string[] headers = { "#", "Month", "Meter No.", "Units", "Cost/Unit", "Additional", "Total (PKR)", "Status" };
                foreach (string h in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, _headerFont));
                    cell.BackgroundColor = _headerBgColor;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 6;
                    table.AddCell(cell);
                }
                int row = 1;
                decimal totalAmount = 0;
                foreach (var bill in bills)
                {
                    table.AddCell(CreateCell(row.ToString()));
                    table.AddCell(CreateCell(bill.BillMonth.ToString("MMM yyyy")));
                    table.AddCell(CreateCell(bill.MeterNumber));
                    table.AddCell(CreateCell(bill.UnitsConsumed.ToString("N0")));
                    table.AddCell(CreateCell(bill.CostPerUnit.ToString("N2")));
                    table.AddCell(CreateCell(bill.AdditionalCharges.ToString("N2")));
                    table.AddCell(CreateCell(bill.TotalAmount.ToString("N2")));
                    table.AddCell(CreateCell(bill.Status));
                    totalAmount += bill.TotalAmount;
                    row++;
                }
                doc.Add(table);
                doc.Add(new Paragraph(" "));
                AddParagraph(doc, $"Grand Total: PKR {totalAmount:N2}");
            }
            finally
            {
                doc.Close();
            }
        }
        public void GenerateBudgetReport(List<Budget> budgets, string filePath)
        {
            Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();
                AddTitle(doc, "Budget Report");
                AddParagraph(doc, $"Generated on: {DateTime.Now:dd MMMM yyyy, hh:mm tt}");
                doc.Add(new Paragraph(" "));
                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100;
                string[] headers = { "Month", "Budget (PKR)", "Actual (PKR)", "Remaining (PKR)", "Status" };
                foreach (string h in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, _headerFont));
                    cell.BackgroundColor = _headerBgColor;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 6;
                    table.AddCell(cell);
                }
                foreach (var budget in budgets)
                {
                    table.AddCell(CreateCell(budget.BudgetMonth.ToString("MMM yyyy")));
                    table.AddCell(CreateCell(budget.BudgetAmount.ToString("N2")));
                    table.AddCell(CreateCell(budget.ActualAmount.ToString("N2")));
                    table.AddCell(CreateCell(budget.GetRemainingAmount().ToString("N2")));
                    table.AddCell(CreateCell(budget.Status));
                }
                doc.Add(table);
            }
            finally
            {
                doc.Close();
            }
        }
        public void GeneratePredictionReport(List<Prediction> predictions, string filePath)
        {
            Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();
                AddTitle(doc, "Prediction Report");
                AddParagraph(doc, $"Generated on: {DateTime.Now:dd MMMM yyyy, hh:mm tt}");
                doc.Add(new Paragraph(" "));
                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;
                string[] headers = { "Month", "Predicted Units", "Predicted Amount", "Actual Units", "Actual Amount", "Accuracy" };
                foreach (string h in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, _headerFont));
                    cell.BackgroundColor = _headerBgColor;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 6;
                    table.AddCell(cell);
                }
                foreach (var pred in predictions)
                {
                    table.AddCell(CreateCell(pred.PredictionMonth.ToString("MMM yyyy")));
                    table.AddCell(CreateCell(pred.PredictedUnits.ToString("N0")));
                    table.AddCell(CreateCell(pred.PredictedAmount.ToString("N2")));
                    table.AddCell(CreateCell(pred.ActualUnits?.ToString("N0") ?? "N/A"));
                    table.AddCell(CreateCell(pred.ActualAmount?.ToString("N2") ?? "N/A"));
                    table.AddCell(CreateCell(pred.Accuracy?.ToString("N1") + "%" ?? "N/A"));
                }
                doc.Add(table);
            }
            finally
            {
                doc.Close();
            }
        }
        public void GenerateFromDataTable(DataTable dataTable, string filePath, string title)
        {
            Document doc = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();
                AddTitle(doc, title);
                AddParagraph(doc, $"Generated on: {DateTime.Now:dd MMMM yyyy, hh:mm tt}");
                AddParagraph(doc, $"Total Records: {dataTable.Rows.Count}");
                doc.Add(new Paragraph(" "));
                PdfPTable table = new PdfPTable(dataTable.Columns.Count);
                table.WidthPercentage = 100;
                foreach (DataColumn col in dataTable.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(col.ColumnName, _headerFont));
                    cell.BackgroundColor = _headerBgColor;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 5;
                    table.AddCell(cell);
                }
                foreach (DataRow row in dataTable.Rows)
                {
                    foreach (DataColumn col in dataTable.Columns)
                    {
                        table.AddCell(CreateCell(row[col].ToString()));
                    }
                }
                doc.Add(table);
            }
            finally
            {
                doc.Close();
            }
        }
        private void AddTitle(Document doc, string title)
        {
            Paragraph p = new Paragraph(title, _titleFont);
            p.Alignment = Element.ALIGN_CENTER;
            p.SpacingAfter = 10;
            doc.Add(p);
        }
        private void AddParagraph(Document doc, string text)
        {
            Paragraph p = new Paragraph(text, _smallFont);
            p.Alignment = Element.ALIGN_CENTER;
            p.SpacingAfter = 3;
            doc.Add(p);
        }
        private PdfPCell CreateCell(string text)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, _normalFont));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 5;
            return cell;
        }
    }
}
