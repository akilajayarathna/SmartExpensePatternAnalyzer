using iTextSharp.text.pdf;
using iTextSharp.text;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    public class PDFGenerator
    {
        // Fonts
        private readonly Font titleFont = new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD);
        private readonly Font headingFont = new Font(Font.FontFamily.HELVETICA, 13, Font.BOLD);
        private readonly Font normalFont = new Font(Font.FontFamily.HELVETICA, 11, Font.NORMAL);
        private readonly Font boldFont = new Font(Font.FontFamily.HELVETICA, 11, Font.BOLD);
        private readonly Font smallFont = new Font(Font.FontFamily.HELVETICA, 9, Font.NORMAL);

        public string GenerateReport(
            int month, int year,
            MonthlySummary summary,
            FinancialScore score,
            List<CategorySummary> categories,
            List<SpikeAlert> spikeAlerts,
            List<string> recommendations)
        {
            // Save to user's Documents folder
            string fileName = string.Format("FinancialReport_{0}_{1}.pdf", month, year);
            string filePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                fileName);

            Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            // ── Title ─────────────────────────────────────────────────
            doc.Add(new Paragraph("Financial Report", titleFont));
            doc.Add(new Paragraph(
                System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month)
                + " " + year, normalFont));
            doc.Add(new Paragraph("Generated: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                smallFont));
            doc.Add(Chunk.NEWLINE);

            // ── Section 1: Executive Summary ──────────────────────────
            doc.Add(new Paragraph("1. Executive Summary", headingFont));
            doc.Add(Chunk.NEWLINE);

            if (summary != null)
            {
                PdfPTable summaryTable = new PdfPTable(2);
                summaryTable.WidthPercentage = 60;
                AddTableRow(summaryTable, "Total Income",
                    "LKR " + summary.TotalIncome.ToString("N2"), boldFont, normalFont);
                AddTableRow(summaryTable, "Total Expense",
                    "LKR " + summary.TotalExpense.ToString("N2"), boldFont, normalFont);
                AddTableRow(summaryTable, "Total Savings",
                    "LKR " + summary.TotalSavings.ToString("N2"), boldFont, normalFont);
                AddTableRow(summaryTable, "Spending Trend",
                    summary.TrendDirection + " (" +
                    summary.TrendChangePercent.ToString("N1") + "%)", boldFont, normalFont);
                doc.Add(summaryTable);
            }
            else
            {
                doc.Add(new Paragraph("No summary data available for this month.", normalFont));
            }

            doc.Add(Chunk.NEWLINE);

            // ── Section 2: Financial Health Score ─────────────────────
            doc.Add(new Paragraph("2. Financial Health Score", headingFont));
            doc.Add(Chunk.NEWLINE);

            if (score != null)
            {
                doc.Add(new Paragraph("Score: " + score.FinalScore.ToString("N1") + " / 100",
                    boldFont));
                doc.Add(new Paragraph("Classification: " + score.Classification, boldFont));
                doc.Add(Chunk.NEWLINE);

                PdfPTable scoreTable = new PdfPTable(2);
                scoreTable.WidthPercentage = 60;
                AddTableRow(scoreTable, "Savings Ratio",
                    (score.SavingsRatio * 100).ToString("N1") + "%", boldFont, normalFont);
                AddTableRow(scoreTable, "Stability Index",
                    (score.StabilityIndex * 100).ToString("N1") + "%", boldFont, normalFont);
                AddTableRow(scoreTable, "Essential Ratio",
                    (score.EssentialRatio * 100).ToString("N1") + "%", boldFont, normalFont);
                doc.Add(scoreTable);

                doc.Add(Chunk.NEWLINE);
                string explanation = GetScoreExplanation(score.Classification);
                doc.Add(new Paragraph(explanation, normalFont));
            }
            else
            {
                doc.Add(new Paragraph("Score not available for this month.", normalFont));
            }

            doc.Add(Chunk.NEWLINE);

            // ── Section 3: Category Breakdown ─────────────────────────
            doc.Add(new Paragraph("3. Category Breakdown", headingFont));
            doc.Add(Chunk.NEWLINE);

            if (categories != null && categories.Count > 0)
            {
                PdfPTable catTable = new PdfPTable(4);
                catTable.WidthPercentage = 100;
                catTable.SetWidths(new float[] { 3f, 2f, 2f, 2f });

                // Header row
                catTable.AddCell(new PdfPCell(new Phrase("Category", boldFont)));
                catTable.AddCell(new PdfPCell(new Phrase("Amount (LKR)", boldFont)));
                catTable.AddCell(new PdfPCell(new Phrase("% of Total", boldFont)));
                catTable.AddCell(new PdfPCell(new Phrase("Type", boldFont)));

                foreach (CategorySummary cat in categories)
                {
                    catTable.AddCell(new Phrase(cat.CategoryName, normalFont));
                    catTable.AddCell(new Phrase(cat.TotalAmount.ToString("N2"), normalFont));
                    catTable.AddCell(new Phrase(cat.Percentage.ToString("N1") + "%", normalFont));
                    catTable.AddCell(new Phrase(
                        cat.IsEssential ? "Essential" : "Non-Essential", normalFont));
                }

                doc.Add(catTable);
            }
            else
            {
                doc.Add(new Paragraph("No expense data available for this month.", normalFont));
            }

            doc.Add(Chunk.NEWLINE);

            // ── Section 4: Recommendations ────────────────────────────
            doc.Add(new Paragraph("4. Recommendations", headingFont));
            doc.Add(Chunk.NEWLINE);

            if (recommendations != null && recommendations.Count > 0)
            {
                foreach (string rec in recommendations)
                {
                    doc.Add(new Paragraph("• " + rec, normalFont));
                    doc.Add(Chunk.NEWLINE);
                }
            }

            // ── Section 5: Risk Alerts ────────────────────────────────
            doc.Add(new Paragraph("5. Risk Alerts", headingFont));
            doc.Add(Chunk.NEWLINE);

            if (spikeAlerts != null && spikeAlerts.Count > 0)
            {
                foreach (SpikeAlert alert in spikeAlerts)
                {
                    doc.Add(new Paragraph("⚠ " + alert.AlertMessage, normalFont));
                    doc.Add(Chunk.NEWLINE);
                }
            }
            else
            {
                doc.Add(new Paragraph("No spending spikes detected this month.", normalFont));
            }

            doc.Close();
            return filePath;
        }

        // Helper — adds a two-column row to a table
        private void AddTableRow(PdfPTable table, string label, string value,
                                  Font labelFont, Font valueFont)
        {
            table.AddCell(new PdfPCell(new Phrase(label, labelFont)));
            table.AddCell(new PdfPCell(new Phrase(value, valueFont)));
        }

        private string GetScoreExplanation(string classification)
        {
            switch (classification)
            {
                case "Excellent":
                    return "Your financial health is excellent. You are saving well and " +
                           "maintaining stable spending habits. Keep it up.";
                case "Stable":
                    return "Your finances are stable. There is room to improve your " +
                           "savings ratio. Consider reducing non-essential spending slightly.";
                case "Risk":
                    return "Your financial health is at risk. Your savings ratio or " +
                           "spending stability needs attention. Review your expenses this month.";
                case "Critical":
                    return "Your financial health is critical. Immediate action is " +
                           "recommended. Reduce non-essential spending as much as possible.";
                default:
                    return string.Empty;
            }
        }

    }
}
