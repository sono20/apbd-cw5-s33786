namespace LegacyRenewalApp;

public class CardPaymentFee : IPaymentFeeStrategy
{
    public bool AppliesTo(string paymentMethod)
    {
        return paymentMethod == "CARD";
    }

    public (decimal amount, string note) Calculate(decimal subtotal)
    {
        return (subtotal * 0.02m, "card payment fee; ");
    }
}