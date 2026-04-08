namespace LegacyRenewalApp;

public class LongTermDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seats)
    {
        return customer.YearsWithCompany >= 5;
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan,
        int seats)
    {
        return (baseAmount * 0.10m, "long-term loyalty discount; ");
    }
}