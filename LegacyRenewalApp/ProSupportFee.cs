namespace LegacyRenewalApp;

public class ProSupportFee : ISupportFeeStrategy
{
    public bool AppliesTo(string planCode)
    {
        return planCode == "PRO";
    }

    public (decimal amount, string note) Calculate()
    {
        return (400m, "premium support included; ");
    }
}