namespace LegacyRenewalApp;

public class LegacyInvoiceRepository : IInvoiceRepository
{
    public void Save(RenewalInvoice invoice)
    {
        LegacyBillingGateway.SaveInvoice(invoice);
    }
}