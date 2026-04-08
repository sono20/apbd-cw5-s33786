namespace LegacyRenewalApp;

public class LegacyInvoiceNotifier : IInvoiceNotifier
{
    public void Notify(string email, string subject, string body)
    {
        LegacyBillingGateway.SendEmail(email, subject, body);
    }
}