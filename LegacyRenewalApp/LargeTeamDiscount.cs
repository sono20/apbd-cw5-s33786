namespace LegacyRenewalApp;

public class LargeTeamDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seatCount)
    {
        return seatCount >= 50;
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan subscriptionPlan, int seatCount)
    {
        return (baseAmount * 0.12m, "large team discount; ");
    }
}