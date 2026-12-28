public interface ICostCalculationStrategy
{
    public int CalculateTotalCost(int price, int count);
    public string GetCalculationName();
}
