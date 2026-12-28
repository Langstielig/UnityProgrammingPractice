using UnityEngine;

public class ShopPricingDemo : MonoBehaviour
{
    private ICostCalculationStrategy totalCost;
    private ICostCalculationStrategy discount;
    private ICostCalculationStrategy quantityDiscount;
    private ICostCalculationStrategy vipDiscount;

    [Header("Components")]
    [SerializeField] private CostManager costManager;

    [Header("Item Info")]
    [SerializeField] private int price;
    [SerializeField] private int count;

    [Header("Discount Info")]
    [SerializeField] [Range(0, 100)] private int sizeOfDiscount;
    [SerializeField] [Range(0, 100)] private int sizeOfVipDiscount;

    private void Awake()
    {
        totalCost = new TotalCostCalculation();
        discount = new DiscountCalculation(sizeOfDiscount);
        quantityDiscount = new QuantityDiscountCalculation();
        vipDiscount = new DiscountCalculation(sizeOfVipDiscount);

        ChangeStrategy(totalCost);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangeStrategy(totalCost);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ChangeStrategy(discount);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ChangeStrategy(quantityDiscount);
        }
        if(Input.GetKeyDown(KeyCode.Alpha4))
        {
            ChangeStrategy(vipDiscount);
        }
        if(Input.GetKeyDown(KeyCode.Space))
        {
            int totalCost;
            string strategyName;

            (totalCost, strategyName) = costManager.CalculateCost(price, count);

            Debug.LogFormat("Действующее правило: {0} \nЦена единицы товара: {1} \nКоличество товаров: {2} \nИтоговая стоимость: {3}", strategyName, price, count, totalCost);
        }
    }

    private void ChangeStrategy(ICostCalculationStrategy strategy)
    {
        string strategyName = costManager.ChangeStrategy(strategy);
        Debug.Log("Выбрана стратегия: " + strategyName);
    }
}
