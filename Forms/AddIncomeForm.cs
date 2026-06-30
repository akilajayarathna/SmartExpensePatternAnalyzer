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
    public partial class AddIncomeForm: Form
    {
        private readonly IncomeService incomeService = new IncomeService();

        // When editing an existing record, this will be set.
        // When adding new, this stays null.
        private Income existingIncome = null;


        public AddIncomeForm()
        {
            InitializeComponent();
        }
        // This constructor is used when opening the form for editing
        public AddIncomeForm(Income income)
        {
            InitializeComponent();
            existingIncome = income;
        }

        private void AddIncomeForm_Load(object sender, EventArgs e)
        {
            dtpDate.MaxDate = DateTime.Today;

            // If editing, pre-fill all fields
            if (existingIncome != null)
            {
                this.lblTitle.Text = "Edit Income";
                dtpDate.Value = existingIncome.IncomeDate;
                txtAmount.Text = existingIncome.Amount.ToString();
                cmbSource.Text = existingIncome.Source;
                txtDescription.Text = existingIncome.Description;
                btnSave.Text = "Update Income";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string result;

            if (existingIncome == null)
            {
                // Adding new income
                result = incomeService.AddIncome(
                    dtpDate.Value.ToShortDateString(),
                    txtAmount.Text,
                    cmbSource.Text,
                    txtDescription.Text
                );
            }
            else
            {
                // Updating existing income
                result = incomeService.UpdateIncome(
                    existingIncome,
                    dtpDate.Value.ToShortDateString(),
                    txtAmount.Text,
                    cmbSource.Text,
                    txtDescription.Text
                );
            }

            if (result == "OK")
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = existingIncome == null
                    ? "Income added successfully."
                    : "Income updated successfully.";
                ClearForm();
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = result;
            }
        }

        private void ClearForm()
        {
            dtpDate.Value = DateTime.Today;
            txtAmount.Text = string.Empty;
            cmbSource.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }

    }
}
