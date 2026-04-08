namespace LegacyRenewalApp;

public class GoldDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seats)
    {
        return customer.Segment == "Gold";
    }
    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan, int seatCount)
    {
       return (baseAmount * 0.10m, "gold discount; ");
    }
}