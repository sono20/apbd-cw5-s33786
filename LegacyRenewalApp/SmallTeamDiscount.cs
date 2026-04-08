namespace LegacyRenewalApp;

public class SmallTeamDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seatCount)
    {
        return seatCount >= 10;
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan,
        int seatCount)
    {
        return (baseAmount * 0.04m, "small team discount; ");
    } 
}