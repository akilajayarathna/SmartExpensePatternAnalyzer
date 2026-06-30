using SmartExpensePatternAnalyzer.DataAccess;
using SmartExpensePatternAnalyzer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartExpensePatternAnalyzer.BusinessLogic
{
    class UserService
    {
        private readonly UserDAO userDAO = new UserDAO();

        public string SaveUser(string userName, string incomeText,
                               string savingsText, string thresholdText)
        {
            // Validate name
            if (string.IsNullOrWhiteSpace(userName))
                return "Please enter your name.";

            // Validate income
            decimal income;
            if (!decimal.TryParse(incomeText, out income) || income <= 0)
                return "Please enter a valid monthly income greater than zero.";

            // Validate savings goal
            decimal savings;
            if (!decimal.TryParse(savingsText, out savings) || savings < 0)
                return "Please enter a valid savings goal.";

            // Validate threshold
            decimal threshold;
            if (!decimal.TryParse(thresholdText, out threshold) || threshold <= 0)
                return "Please enter a valid anomaly threshold greater than zero.";

            User user = new User
            {
                UserID = SessionManager.CurrentUserID,
                UserName = userName.Trim(),
                MonthlyIncome = income,
                SavingsGoal = savings,
                AnomalyThreshold = threshold
            };

            bool success;
            if (SessionManager.CurrentUserID == 0)
                success = userDAO.Insert(user);
            else
                success = userDAO.Update(user);

            if (success)
            {
                // Update session so all forms get latest values immediately
                User saved = userDAO.GetUser();
                SessionManager.CurrentUserID = saved.UserID;
                SessionManager.UserName = saved.UserName;
                SessionManager.MonthlyIncome = saved.MonthlyIncome;
                SessionManager.SavingsGoal = saved.SavingsGoal;
                SessionManager.AnomalyThreshold = saved.AnomalyThreshold;
                return "OK";
            }

            return "Failed to save. Please try again.";
        }

        public User LoadUser()
        {
            return userDAO.GetUser();
        }

        }
    }
