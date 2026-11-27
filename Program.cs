using System;
using System.Collections.Generic;
using System.Globalization;
using Marketplace.Domain;
using Marketplace.Services;

namespace Marketplace;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        PrintSection("1. ПРОФИЛЬ ПОКУПАТЕЛЯ С NULLABLE-ПОЛЯМИ");

        CustomerProfile anna = new() { FullName = "Анна", Email = null };
        Console.WriteLine($"GetEmail() при Email == null: \"{anna.GetEmail()}\"");
        Console.WriteLine($"GetDisplayName() без отчества: \"{anna.GetDisplayName()}\"");

        CustomerProfile petr = new()
        {
            FullName = "Пётр",
            MiddleName = "Сергеевич",
            Email = "  PETR@EXAMPLE.COM  "
        };
        Console.WriteLine($"GetDisplayName() с отчеством: \"{petr.GetDisplayName()}\"");
        Console.WriteLine($"TryNormalizeEmail(): \"{petr.TryNormalizeEmail()}\"");
        Console.WriteLine($"LooksLikeEmail(null): {ContactRules.LooksLikeEmail(null)}");
        Console.WriteLine($"LooksLikeEmail(\"a@b\"): {ContactRules.LooksLikeEmail("a@b")}");

        anna.EnsureEmail();
        Console.WriteLine($"После EnsureEmail() GetEmail(): \"{anna.GetEmail()}\"");

        PrintSection("2. PREMIUM-ПОКУПАТЕЛЬ");

        PremiumCustomer vip = new(10) { FullName = "Анна" };
        Console.WriteLine($"GetPremiumInfo(): \"{vip.GetPremiumInfo()}\"");
        Console.WriteLine($"DiscountPercent: {vip.DiscountPercent}");

        PrintSection("3. СЕРВИС ЗАКАЗОВ");

        OrderService orderService = new();

        Console.WriteLine($"BuildGreeting(null): \"{orderService.BuildGreeting(null)}\"");
        Console.WriteLine($"BuildGreeting(anna): \"{orderService.BuildGreeting(anna)}\"");
        Console.WriteLine($"GetDiscount(vip): {orderService.GetDiscount(vip)}");
        Console.WriteLine($"GetDiscount(anna): {orderService.GetDiscount(anna)}");
        Console.WriteLine($"GetDiscount(null): {orderService.GetDiscount(null)}");
        Console.WriteLine($"GetEmail(null): \"{orderService.GetEmail(null)}\"");

        List<CartItem> items = new()
        {
            new CartItem(productId: 1, quantity: 2, pricePerUnit: 100),
            new CartItem(productId: 2, quantity: 1, pricePerUnit: 50)
        };
        Console.WriteLine($"GetTotal(items): {orderService.GetTotal(items)}");
        Console.WriteLine($"FormatOrderNumber(1001): \"{orderService.FormatOrderNumber(1001)}\"");

        PrintSection("4. ПРОВЕРКА ИСКЛЮЧИТЕЛЬНЫХ СИТУАЦИЙ");

        RunValidationCheck(
            "Rating = 7 выбрасывает исключение",
            () => anna.Rating = 7);

        RunValidationCheck(
            "PremiumCustomer(60) выбрасывает исключение",
            () => new PremiumCustomer(60) { FullName = "Тест" });

        RunValidationCheck(
            "OrderService.GetTotal(null) выбрасывает исключение",
            () => orderService.GetTotal(null));

        PrintSection("ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА");
    }

    private static void RunValidationCheck(string description, Action action)
    {
        try
        {
            action();
            Console.WriteLine($"[НЕ ПРОЙДЕНО] {description}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"[УСПЕХ] {description}");
            Console.WriteLine($"Причина: {exception.Message}");
        }
    }

    private static void PrintSection(string title)
    {
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine(title);
        Console.WriteLine("==================================================");
    }
}