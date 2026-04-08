namespace LegacyRenewalApp;

public class InvoicePaymentFee : IPaymentFeeStrategy
{
    public bool AppliesTo(string paymentMethod)
    {
        return paymentMethod == "INVOICE";
    }

    public (decimal amount, string note) Calculate(decimal subtotal)
    {
        return (0m, "invoice payment; ");
    }
    
}