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
    public partial class MainMenuForm: Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + SessionManager.UserName;
        }

        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            new AddIncomeForm().ShowDialog();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            new AddExpenseForm().ShowDialog();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            new TransactionListForm().ShowDialog();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new DashboardForm().ShowDialog();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            new ReportForm().ShowDialog();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            new SettingsForm().ShowDialog();
            // Refresh welcome label in case name was changed
            lblWelcome.Text = "Welcome, " + SessionManager.UserName;
        }

    }
}
