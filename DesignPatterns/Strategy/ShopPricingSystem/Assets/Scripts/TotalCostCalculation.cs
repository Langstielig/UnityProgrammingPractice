public class TotalCostCalculation : ICostCalculationStrategy
{
    public int CalculateTotalCost(int price, int count)
    {
        return price * count;
    }

    public string GetCalculationName()
    {
        return "Полная стоимость";
    }
}
