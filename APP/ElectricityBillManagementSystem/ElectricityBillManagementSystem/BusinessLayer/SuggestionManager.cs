using System;
using System.Collections;
using System.Collections.Generic;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // generates energy saving suggestions
    public class SuggestionManager : BaseManager
    {
        private ArrayList _suggestions;
        private HashSet<string> _uniqueCategories;
        public SuggestionManager() : base(Logger.Instance, null)
        {
            _suggestions = new ArrayList();
            _uniqueCategories = new HashSet<string>();
        }
        public List<EnergySuggestion> GenerateSuggestions(int userId, decimal unitsConsumed,
            decimal budgetAmount, decimal actualAmount)
        {
            _suggestions.Clear();
            _uniqueCategories.Clear();
            if (unitsConsumed > 500)
            {
                AddSuggestion(userId, "AC Usage",
                    "Consider reducing air conditioning usage during peak hours (2PM-5PM). " +
                    "Set AC temperature to 24-26°C for optimal energy saving.", "High");
            }
            if (unitsConsumed > 300)
            {
                AddSuggestion(userId, "Peak Hours",
                    "Avoid using heavy appliances (washing machine, iron, water heater) " +
                    "during peak hours (6PM-10PM) to reduce electricity cost.", "High");
            }
            if (unitsConsumed > 200)
            {
                AddSuggestion(userId, "LED Bulbs",
                    "Replace traditional bulbs with LED bulbs. LED bulbs consume 75% less " +
                    "energy and last 25 times longer.", "Medium");
            }
            if (budgetAmount > 0 && actualAmount > budgetAmount)
            {
                AddSuggestion(userId, "Budget Exceeded",
                    "You have exceeded your monthly budget! Turn off unused appliances, " +
                    "unplug chargers, and reduce standby power consumption.", "High");
            }
            if (unitsConsumed > 400)
            {
                AddSuggestion(userId, "Appliance Upgrade",
                    "Consider upgrading to energy-efficient appliances (inverter AC, " +
                    "inverter refrigerator). They can save 30-50% energy.", "Medium");
            }
            if (unitsConsumed <= 200)
            {
                AddSuggestion(userId, "Excellent Usage",
                    "Great job! Your electricity consumption is efficient. " +
                    "Keep maintaining your current energy habits.", "Low");
            }
            AddSuggestion(userId, "Regular Maintenance",
                "Get regular maintenance of electrical appliances. Clean AC filters monthly " +
                "and service appliances annually for optimal performance.", "Low");
            List<EnergySuggestion> result = new List<EnergySuggestion>();
            foreach (object item in _suggestions)
            {
                result.Add((EnergySuggestion)item);
            }
            LogInfo($"Generated {result.Count} suggestions for UserID: {userId}");
            return result;
        }
        private void AddSuggestion(int userId, string category, string text, string priority)
        {
            if (_uniqueCategories.Add(category))
            {
                EnergySuggestion suggestion = new EnergySuggestion(userId, category, text, priority);
                _suggestions.Add(suggestion);
            }
        }
        public List<string> GetUniqueCategories()
        {
            return new List<string>(_uniqueCategories);
        }
    }
}
