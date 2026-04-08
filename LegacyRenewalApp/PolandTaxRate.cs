namespace LegacyRenewalApp;

public class PolandTaxRate : ITaxRateStrategy
{
    public bool AppliesTo(string taxRate)
    {
        return taxRate == "Poland";
    }

    public decimal Calculate()
    {
        return 0.23m;
    }
}