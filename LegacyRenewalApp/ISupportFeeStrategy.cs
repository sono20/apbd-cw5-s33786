namespace LegacyRenewalApp;

public interface ISupportFeeStrategy
{
    bool AppliesTo(string planCode);
    (decimal amount, string note) Calculate();

}