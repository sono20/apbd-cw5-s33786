namespace LegacyRenewalApp;

public class NorwayTaxRate : ITaxRateStrategy
{
    public bool AppliesTo(string taxRate)
    {
        return taxRate == "Norway";
    }

    public decimal Calculate()
    {
        return 0.25m;
    }
}
