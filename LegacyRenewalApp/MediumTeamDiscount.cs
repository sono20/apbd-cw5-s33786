namespace LegacyRenewalApp;

public class MediumTeamDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan subscriptionPlan, int seats)
    {
        return seats >= 20;
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer,
        SubscriptionPlan subscriptionPlan, int seats)
    {
        return (baseAmount * 0.08m, "medium team discount; ");
    }
    
}