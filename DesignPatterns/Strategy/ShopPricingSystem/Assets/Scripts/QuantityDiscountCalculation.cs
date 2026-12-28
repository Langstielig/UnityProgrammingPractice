public class QuantityDiscountCalculation : ICostCalculationStrategy
{
    private const int itemNumber = 3;

    public int CalculateTotalCost(int price, int count)
    {
        int freeCount = count / itemNumber;
        return price * (count - freeCount);
    }

    public string GetCalculationName()
    {
        return itemNumber.ToString() + " по цене " + (itemNumber - 1).ToString();
    }
}
