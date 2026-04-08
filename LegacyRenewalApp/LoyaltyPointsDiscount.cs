using System;

namespace LegacyRenewalApp;

public class LoyaltyPointsDiscount : IDiscountStrategy
{
    public bool AppliesTo(Customer customer, SubscriptionPlan subscriptionPlan, int seats)
    {
        return customer.LoyaltyPoints > 0;
    }

    public (decimal amount, string note) Calculate(decimal baseAmount, Customer customer,
        SubscriptionPlan subscriptionPlan, int seats)
    {
        int points = Math.Min(customer.LoyaltyPoints, 200);
        return (points, $"loyalty points used: {points}; ");
    }
}