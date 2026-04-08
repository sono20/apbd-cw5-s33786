namespace LegacyRenewalApp;

public class BasicLoyaltyDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seatCount)
    {
        return customer.YearsWithCompany >= 2;
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan,
        int seatCount)
    {
        return (baseAmount * 0.03m, "basic loyalty discount; ");
    }
}