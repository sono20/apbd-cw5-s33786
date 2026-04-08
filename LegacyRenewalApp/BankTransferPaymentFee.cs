namespace LegacyRenewalApp;

public class BankTransferPaymentFee : IPaymentFeeStrategy
{
    public bool AppliesTo(string paymentMethod)
    {
        return paymentMethod == "BANK_TRANSFER";
    }

    public (decimal amount, string note) Calculate(decimal subtotal)
    {
        return (subtotal * 0.01m, "bank transfer fee; ");
    }
}