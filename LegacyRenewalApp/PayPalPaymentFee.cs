namespace LegacyRenewalApp;

public class PayPalPaymentFee : IPaymentFeeStrategy
{
    public bool AppliesTo(string paymentMethod)
    {
        return paymentMethod == "PAYPAL";
    }

    public (decimal amount, string note) Calculate(decimal subtotal)
    {
        return (subtotal * 0.035m, "paypal fee; ");
    }
    
}