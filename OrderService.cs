using System.Diagnostics.CodeAnalysis;
using OrderId = System.Int32;
using Marketplace.Domain;

namespace Marketplace.Services;

public class OrderService
{
    public string BuildGreeting(CustomerProfile? customer)
    {
        return customer?.FullName ?? "гость";
    }

    public int GetDiscount(CustomerProfile? customer)
    {
        return customer is PremiumCustomer premium ? premium.DiscountPercent : 0;
    }

    public string GetEmail(CustomerProfile? customer)
    {
        return customer?.Email ?? ContactRules.UnknownEmail;
    }

    public int GetTotal(IEnumerable<CartItem>? items)
    {
        EnsureItems(items);
        return new CheckoutService().GetTotal(items);
    }

    public string FormatOrderNumber(OrderId id) => $"Заказ №{id}";

    private static void EnsureItems([NotNull] IEnumerable<CartItem>? items)
    {
        ArgumentNullException.ThrowIfNull(items);
    }
}
