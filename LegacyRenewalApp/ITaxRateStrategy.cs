namespace LegacyRenewalApp;

public interface ITaxRateStrategy
{
    bool AppliesTo(string taxRate);
    decimal Calculate();
}