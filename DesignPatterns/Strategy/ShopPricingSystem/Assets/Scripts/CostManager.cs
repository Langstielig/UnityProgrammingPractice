using System;
using UnityEngine;

public class CostManager : MonoBehaviour
{
    private ICostCalculationStrategy strategy;

    public string ChangeStrategy(ICostCalculationStrategy strategy)
    {
        if(strategy == null)
        {
            throw new ArgumentNullException(nameof(strategy));
        }

        this.strategy = strategy;
        return strategy.GetCalculationName();
    }

    public (int cost, string strategyName) CalculateCost(int price, int count)
    {
        if(price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), price, "Price must be greater than or equal to 0");
        }
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "Count must be greater than or equal to 0");
        }
        if (strategy == null)
        {
            throw new InvalidOperationException("Cost calculation strategy has not been assigned.");
        }

        string name = strategy.GetCalculationName();

        int cost = strategy.CalculateTotalCost(price, count);
        return (cost, name);
    }
}
