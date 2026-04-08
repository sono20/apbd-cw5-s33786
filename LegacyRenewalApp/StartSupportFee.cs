namespace LegacyRenewalApp;

public class StartSupportFee : ISupportFeeStrategy
{
    public bool AppliesTo(string planCode)
    {
        return planCode == "Start";
    }

    public (decimal amount, string note) Calculate()
    {
        return (250m, "premium support included; ");
    }
}