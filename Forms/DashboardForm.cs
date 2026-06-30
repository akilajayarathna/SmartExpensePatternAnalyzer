using SmartExpensePatternAnalyzer.BusinessLogic;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartExpensePatternAnalyzer.Forms
{
    public partial class DashboardForm: Form
    {
        private readonly DashboardService dashboardService = new DashboardService();


        public DashboardForm()
        {
            InitializeComponent();
        }
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Populate dropdowns
            for (int m = 1; m <= 12; m++)
                cmbMonth.Items.Add(m);

            for (int y = DateTime.Today.Year; y >= DateTime.Today.Year - 2; y--)
                cmbYear.Items.Add(y);

            cmbMonth.SelectedItem = DateTime.Today.Month;
            cmbYear.SelectedItem = DateTime.Today.Year;

            LoadDashboard();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            int month = (int)cmbMonth.SelectedItem;
            int year = (int)cmbYear.SelectedItem;

            DashboardData data = dashboardService.GetDashboardData(
                SessionManager.CurrentUserID, month, year);

            LoadSummaryLabels(data.Summary);
            LoadScorePanel(data.Score);
            LoadLineChart(data.AllMonths);
            LoadPieChart(data.Categories);
            LoadBarChart(data.Summary);
            LoadAlerts(data.SpikeAlerts);
        }

        // ── Summary labels ────────────────────────────────────────────
        private void LoadSummaryLabels(MonthlySummary summary)
        {
            if (summary == null)
            {
                lblTotalIncome.Text = "Income: No data";
                lblTotalExpense.Text = "Expense: No data";
                lblTotalSavings.Text = "Savings: No data";
                lblTrend.Text = "Trend: No data";
                return;
            }

            lblTotalIncome.Text = "Income:  LKR " + summary.TotalIncome.ToString("N2");
            lblTotalExpense.Text = "Expense: LKR " + summary.TotalExpense.ToString("N2");
            lblTotalSavings.Text = "Savings: LKR " + summary.TotalSavings.ToString("N2");
            lblTrend.Text = "Trend: " + summary.TrendDirection
                                 + " (" + summary.TrendChangePercent.ToString("N1") + "%)";

            // Colour the trend label
            if (summary.TrendDirection == "INCREASING")
                lblTrend.ForeColor = Color.Red;
            else if (summary.TrendDirection == "DECREASING")
                lblTrend.ForeColor = Color.Green;
            else
                lblTrend.ForeColor = Color.Gray;
        }

        // ── Score panel ───────────────────────────────────────────────
        private void LoadScorePanel(FinancialScore score)
        {
            if (score == null)
            {
                lblScore.Text = "Score: No data";
                lblClassification.Text = string.Empty;
                panelScore.BackColor = Color.LightGray;
                return;
            }

            lblScore.Text = score.FinalScore.ToString("N1") + " / 100";
            lblClassification.Text = score.Classification;

            switch (score.ColorCode)
            {
                case "Green": panelScore.BackColor = Color.LightGreen; break;
                case "Blue": panelScore.BackColor = Color.LightBlue; break;
                case "Amber": panelScore.BackColor = Color.Orange; break;
                case "Red": panelScore.BackColor = Color.Salmon; break;
                default: panelScore.BackColor = Color.LightGray; break;
            }
        }

        // ── Line chart — monthly expense trend ────────────────────────
        private void LoadLineChart(List<MonthlySummary> allMonths)
        {
            formsPlotLine.Plot.Clear();

            if (allMonths == null || allMonths.Count == 0)
            {
                formsPlotLine.Refresh();
                return;
            }

            double[] xValues = new double[allMonths.Count];
            double[] yValues = new double[allMonths.Count];
            string[] labels = new string[allMonths.Count];

            for (int i = 0; i < allMonths.Count; i++)
            {
                xValues[i] = i;
                yValues[i] = (double)allMonths[i].TotalExpense;
                labels[i] = allMonths[i].Month + "/" + allMonths[i].Year;
            }

            formsPlotLine.Plot.AddScatterLines(xValues, yValues,
                color: System.Drawing.Color.CornflowerBlue, lineWidth: 2);

            formsPlotLine.Plot.XAxis.ManualTickPositions(xValues, labels);
            formsPlotLine.Plot.Title("Monthly Expense Trend");
            formsPlotLine.Plot.YLabel("Amount (LKR)");
            formsPlotLine.Refresh();
        }

        // ── Pie chart — category breakdown ────────────────────────────
        private void LoadPieChart(List<CategorySummary> categories)
        {
            formsPlotPie.Plot.Clear();

            if (categories == null || categories.Count == 0)
            {
                formsPlotPie.Refresh();
                return;
            }

            double[] slices = new double[categories.Count];
            string[] labels = new string[categories.Count];

            for (int i = 0; i < categories.Count; i++)
            {
                slices[i] = (double)categories[i].TotalAmount;
                labels[i] = categories[i].CategoryName;
            }

            var pie = formsPlotPie.Plot.AddPie(slices);
            pie.SliceLabels = labels;
            pie.ShowLabels = true;
            pie.ShowPercentages = true;
            
            formsPlotPie.Plot.Title("Expense by Category");
            formsPlotPie.Refresh();
        }

        // ── Bar chart — income vs expense ─────────────────────────────
        private void LoadBarChart(MonthlySummary summary)
        {
            formsPlotBar.Plot.Clear();

            if (summary == null)
            {
                formsPlotBar.Refresh();
                return;
            }

            double[] values = { (double)summary.TotalIncome, (double)summary.TotalExpense };
            string[] labels = { "Income", "Expense" };
            double[] positions = { 0, 1 };

            var bar = formsPlotBar.Plot.AddBar(values, positions);
            bar.FillColor = System.Drawing.Color.SteelBlue;

            formsPlotBar.Plot.XAxis.ManualTickPositions(positions, labels);
            formsPlotBar.Plot.Title("Income vs Expense");
            formsPlotBar.Plot.YLabel("Amount (LKR)");
            formsPlotBar.Refresh();
        }

        // ── Spike alerts list ─────────────────────────────────────────
        private void LoadAlerts(List<SpikeAlert> alerts)
        {
            lstAlerts.Items.Clear();

            if (alerts == null || alerts.Count == 0)
            {
                lstAlerts.Items.Add("No spending spikes detected this month.");
                return;
            }

            foreach (SpikeAlert alert in alerts)
                lstAlerts.Items.Add("⚠ " + alert.AlertMessage);
        }

    }
}
