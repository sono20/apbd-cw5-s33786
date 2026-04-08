namespace LegacyRenewalApp;

public class CzechRepublicTaxRate : ITaxRateStrategy
{
    public bool AppliesTo(string taxRate)
    {
        return taxRate == "Czech Republic";
    }

    public decimal Calculate()
    {
        return 0.21m;
    }
}