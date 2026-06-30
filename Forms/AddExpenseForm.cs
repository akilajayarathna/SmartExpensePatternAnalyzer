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
    public partial class AddExpenseForm: Form
    {
        private readonly ExpenseService expenseService = new ExpenseService();
        private readonly CategoryDAO categoryDAO = new CategoryDAO();
        private List<Category> categories = new List<Category>();
        private Expense existingExpense = null;


        public AddExpenseForm()
        {
            InitializeComponent();
        }

        public AddExpenseForm(Expense expense)
        {
            InitializeComponent();
            existingExpense = expense;
        }

        private void AddExpenseForm_Load(object sender, EventArgs e)
        {
            dtpDate.MaxDate = DateTime.Today;
            LoadCategories();

            if (existingExpense != null)
            {
                this.Text = "Edit Expense";
                dtpDate.Value = existingExpense.ExpenseDate;
                txtAmount.Text = existingExpense.Amount.ToString();
                txtDescription.Text = existingExpense.Description;

                // Select the matching category in the dropdown
                for (int i = 0; i < cmbCategory.Items.Count; i++)
                {
                    if (categories[i].CategoryID == existingExpense.CategoryID)
                    {
                        cmbCategory.SelectedIndex = i;
                        break;
                    }
                }

                rbEssential.Checked = existingExpense.IsEssential;
                rbNonEssential.Checked = !existingExpense.IsEssential;
                btnSave.Text = "Update Expense";
            }
            else
            {
                rbNonEssential.Checked = true;
            }
        }

        private void LoadCategories()
        {
            categories = categoryDAO.GetAll();
            cmbCategory.Items.Clear();
            foreach (Category cat in categories)
                cmbCategory.Items.Add(cat.CategoryName);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int selectedCategoryID = 0;
            if (cmbCategory.SelectedIndex >= 0)
                selectedCategoryID = categories[cmbCategory.SelectedIndex].CategoryID;

            bool isEssential = rbEssential.Checked;
            string result;
            string spikeMessage;

            if (existingExpense == null)
            {
                result = expenseService.AddExpense(
                    dtpDate.Value.ToShortDateString(),
                    txtAmount.Text,
                    selectedCategoryID,
                    txtDescription.Text,
                    isEssential,
                    out spikeMessage
                );
            }
            else
            {
                result = expenseService.UpdateExpense(
                    existingExpense,
                    dtpDate.Value.ToShortDateString(),
                    txtAmount.Text,
                    selectedCategoryID,
                    txtDescription.Text,
                    isEssential
                );
                spikeMessage = string.Empty;
            }

            if (result == "OK")
            {
                // Show spike alert if detected
                if (!string.IsNullOrEmpty(spikeMessage))
                    MessageBox.Show(spikeMessage, "Spending Spike Detected",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = existingExpense == null
                    ? "Expense added successfully."
                    : "Expense updated successfully.";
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
            cmbCategory.SelectedIndex = -1;
            txtDescription.Text = string.Empty;
            rbNonEssential.Checked = true;
        }

    }
}
