namespace LegacyRenewalApp;

public class EducationDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan plan, int seats)
    {
        return customer.Segment == "Education" && plan.IsEducationEligible;
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer, SubscriptionPlan plan,
        int seats)
    {
        return (baseAmount * 0.20m, "education discount; ");
    }
}