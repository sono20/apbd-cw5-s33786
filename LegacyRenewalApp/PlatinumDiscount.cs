namespace LegacyRenewalApp;

public class PlatinumDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seats)
    {
        return customer.Segment == "Platinum";
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan,
        int seats)
    {
        return (baseAmount * 0.15m, "platinum discount; ");
    }
    
}