namespace LegacyRenewalApp;

public class EnterpriseSupportFee : ISupportFeeStrategy
{
    public bool AppliesTo(string planCode)
    {
        return planCode == "ENTERPRISE";
    }

    public (decimal amount, string note) Calculate()
    {
        return (700m, "premium support included; ");
    }
}