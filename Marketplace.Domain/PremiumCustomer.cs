namespace Marketplace.Domain;

public class PremiumCustomer : CustomerProfile
{
    public int DiscountPercent { get; }

    public PremiumCustomer(int discountPercent) : base()
    {
        if (discountPercent is < 0 or > 50)
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Скидка должна быть от 0 до 50.");

        DiscountPercent = discountPercent;
    }

    public string GetPremiumInfo()
    {
        return $"{base.GetDisplayName()} (скидка {DiscountPercent}%)";
    }
}