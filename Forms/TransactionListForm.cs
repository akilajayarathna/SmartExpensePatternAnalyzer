using SmartExpensePatternAnalyzer.BusinessLogic;
using SmartExpensePatternAnalyzer.DataAccess;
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
    public partial class TransactionListForm: Form
    {
        private readonly IncomeDAO incomeDAO = new IncomeDAO();
        private readonly ExpenseDAO expenseDAO = new ExpenseDAO();
        private readonly IncomeService incomeService = new IncomeService();
        private readonly ExpenseService expenseService = new ExpenseService();

        // We store the raw records so we can pass them to edit forms
        private List<Income> incomeRecords = new List<Income>();
        private List<Expense> expenseRecords = new List<Expense>();


        public TransactionListForm()
        {
            InitializeComponent();
        }

        private void TransactionListForm_Load(object sender, EventArgs e)
        {
            // Populate month dropdown
            for (int m = 1; m <= 12; m++)
                cmbMonth.Items.Add(m);

            // Populate year dropdown — last 3 years
            for (int y = DateTime.Today.Year; y >= DateTime.Today.Year - 2; y--)
                cmbYear.Items.Add(y);

            cmbMonth.SelectedItem = DateTime.Today.Month;
            cmbYear.SelectedItem = DateTime.Today.Year;

            SetupGrid();
            LoadTransactions();
        }

        private void SetupGrid()
        {
            dgvTransactions.AutoGenerateColumns = false;
            dgvTransactions.Columns.Clear();

            // Hidden columns to track type and ID
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "RecordID", HeaderText = "ID", Visible = false });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "RecordType", HeaderText = "Type (hidden)", Visible = false });

            // Visible columns
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Date", HeaderText = "Date", Width = 100 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Type", HeaderText = "Type", Width = 80 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Category", HeaderText = "Category / Source", Width = 140 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Amount", HeaderText = "Amount (LKR)", Width = 120 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Description", HeaderText = "Description", Width = 180 });
        }

        private void LoadTransactions()
        {
            dgvTransactions.Rows.Clear();

            int month = (int)cmbMonth.SelectedItem;
            int year = (int)cmbYear.SelectedItem;

            incomeRecords = incomeDAO.GetByMonth(SessionManager.CurrentUserID, month, year);
            expenseRecords = expenseDAO.GetByMonth(SessionManager.CurrentUserID, month, year);

            // Add income rows
            foreach (Income inc in incomeRecords)
            {
                dgvTransactions.Rows.Add(
                    inc.IncomeID,
                    "Income",
                    inc.IncomeDate.ToShortDateString(),
                    "Income",
                    inc.Source,
                    inc.Amount.ToString("N2"),
                    inc.Description
                );
            }

            // Add expense rows
            foreach (Expense exp in expenseRecords)
            {
                dgvTransactions.Rows.Add(
                    exp.ExpenseID,
                    "Expense",
                    exp.ExpenseDate.ToShortDateString(),
                    "Expense",
                    exp.CategoryName,
                    exp.Amount.ToString("N2"),
                    exp.Description
                );
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please select a record to edit.";
                return;
            }

            DataGridViewRow row = dgvTransactions.SelectedRows[0];
            int recordID = Convert.ToInt32(row.Cells["RecordID"].Value);
            string recType = row.Cells["RecordType"].Value.ToString();

            if (recType == "Income")
            {
                Income income = incomeRecords.Find(i => i.IncomeID == recordID);
                AddIncomeForm editForm = new AddIncomeForm(income);
                editForm.ShowDialog();
            }
            else
            {
                Expense expense = expenseRecords.Find(ex => ex.ExpenseID == recordID);
                AddExpenseForm editForm = new AddExpenseForm(expense);
                editForm.ShowDialog();
            }

            LoadTransactions(); // Refresh after edit
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please select a record to delete.";
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            DataGridViewRow row = dgvTransactions.SelectedRows[0];
            int recordID = Convert.ToInt32(row.Cells["RecordID"].Value);
            string recType = row.Cells["RecordType"].Value.ToString();
            int month = (int)cmbMonth.SelectedItem;
            int year = (int)cmbYear.SelectedItem;

            string result;
            if (recType == "Income")
                result = incomeService.DeleteIncome(recordID, month, year);
            else
                result = expenseService.DeleteExpense(recordID, month, year);

            if (result == "OK")
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Record deleted successfully.";
                LoadTransactions();
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = result;
            }
        }

    }
}
