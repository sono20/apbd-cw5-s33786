namespace LegacyRenewalApp;

public class SilverDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seatCount)
    {
        return customer.Segment == "Silver";
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan, int seatCount)
    {
        return (baseAmount * 0.05m, "silver discount; ");
    }
    
}