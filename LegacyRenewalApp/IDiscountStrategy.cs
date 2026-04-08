namespace LegacyRenewalApp;

public interface IDiscountStrategy
{
    bool AppliesTo(Customer customer, SubscriptionPlan plan, int seatCount);
    (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan, int seatCount);
}