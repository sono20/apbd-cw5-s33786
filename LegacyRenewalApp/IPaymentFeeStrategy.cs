namespace LegacyRenewalApp;

public interface IPaymentFeeStrategy
{
    bool AppliesTo(string paymentMethod);
    (decimal amount, string note) Calculate(decimal subtotal);
}