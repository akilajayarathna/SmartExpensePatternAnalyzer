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
    public partial class SettingsForm: Form
    {
        private readonly UserService userService = new UserService();

        public SettingsForm()
        {
            InitializeComponent();
        }
        private void SettingsForm_Load(object sender, EventArgs e)
        {
            // If user already exists, pre-fill the form
            User user = userService.LoadUser();
            if (user != null)
            {
                txtUserName.Text = user.UserName;
                txtMonthlyIncome.Text = user.MonthlyIncome.ToString();
                txtSavingsGoal.Text = user.SavingsGoal.ToString();
                txtThreshold.Text = user.AnomalyThreshold.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string result = userService.SaveUser(
                txtUserName.Text,
                txtMonthlyIncome.Text,
                txtSavingsGoal.Text,
                txtThreshold.Text
            );

            if (result == "OK")
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Settings saved successfully.";

                // If this is first time setup, open main menu after saving
                if (Application.OpenForms["MainMenuForm"] == null)
                {
                    MainMenuForm mainMenu = new MainMenuForm();
                    mainMenu.Show();
                    this.Hide();
                }
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = result;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
