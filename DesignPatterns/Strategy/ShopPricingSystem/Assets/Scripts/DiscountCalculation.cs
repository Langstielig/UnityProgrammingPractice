using System;

public class DiscountCalculation : ICostCalculationStrategy
{
    private readonly int discount;

    public DiscountCalculation(int discount)
    {
        if (discount < 0 || discount > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(discount), discount, "Discount must be between 0 and 100");
        }

        this.discount = discount;
    }

    public int CalculateTotalCost(int price, int count)
    {
        int totalCost = price * count;
        return totalCost * (100 - discount) / 100;
    }

    public string GetCalculationName()
    {
        return "Стоимость со скидкой " + discount + "%";
    }
}
