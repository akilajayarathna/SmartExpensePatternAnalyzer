using SmartExpensePatternAnalyzer.BusinessLogic;
using SmartExpensePatternAnalyzer.Forms;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartExpensePatternAnalyzer
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // On startup, try to load existing user from DB
            UserService userService = new UserService();
            User existingUser = userService.LoadUser();

            if (existingUser != null)
            {
                // User exists — load into session and go straight to main menu
                SessionManager.CurrentUserID = existingUser.UserID;
                SessionManager.UserName = existingUser.UserName;
                SessionManager.MonthlyIncome = existingUser.MonthlyIncome;
                SessionManager.SavingsGoal = existingUser.SavingsGoal;
                SessionManager.AnomalyThreshold = existingUser.AnomalyThreshold;
                Application.Run(new MainMenuForm());
            }
            else
            {
                // First time running — show settings form first
                Application.Run(new SettingsForm());
            }

        }
    }
}
