namespace LegacyRenewalApp;

public class GermanyTaxRate : ITaxRateStrategy
{
    public bool AppliesTo(string taxRate)
    {
        return taxRate == "Germany";
    }

    public decimal Calculate()
    {
        return 0.19m;
    }
}
    
