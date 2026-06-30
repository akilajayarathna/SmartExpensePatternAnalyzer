using SmartExpensePatternAnalyzer.BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartExpensePatternAnalyzer.Forms
{
    public partial class ReportForm: Form
    {
        private readonly ReportService reportService = new ReportService();
        private string lastFilePath = string.Empty;

        public ReportForm()
        {
            InitializeComponent();
        }
        private void ReportForm_Load(object sender, EventArgs e)
        {
            for (int m = 1; m <= 12; m++)
                cmbMonth.Items.Add(m);

            for (int y = DateTime.Today.Year; y >= DateTime.Today.Year - 2; y--)
                cmbYear.Items.Add(y);

            cmbMonth.SelectedItem = DateTime.Today.Month;
            cmbYear.SelectedItem = DateTime.Today.Year;

            btnOpen.Visible = false;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int month = (int)cmbMonth.SelectedItem;
            int year = (int)cmbYear.SelectedItem;

            lblStatus.ForeColor = System.Drawing.Color.Gray;
            lblStatus.Text = "Generating report...";
            btnOpen.Visible = false;

            string result = reportService.GenerateReport(
                SessionManager.CurrentUserID, month, year);

            if (result.StartsWith("ERROR:"))
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = result.Replace("ERROR: ", "");
            }
            else
            {
                lastFilePath = result;
                lblStatus.ForeColor = System.Drawing.Color.Green;
                lblStatus.Text = "Report saved to: " + result;
                btnOpen.Visible = true;
            }
        }

        // Opens the PDF in the default PDF viewer
        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lastFilePath))
                Process.Start(lastFilePath);
        }

    }
}
