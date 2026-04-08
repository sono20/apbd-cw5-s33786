namespace LegacyRenewalApp;

public interface IInvoiceNotifier
{
    void Notify(string email, string subject, string body);
}