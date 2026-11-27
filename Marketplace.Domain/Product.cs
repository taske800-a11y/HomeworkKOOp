using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Marketplace.Domain;

public sealed class Product
{
    public const int MaxPrice = 1_000_000;

    private static int nextId;

    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.Ordinal)
    {
        "В наличии",
        "Нет в наличии",
        "Под заказ"
    };

    public static readonly DateTime CatalogStartedAt;

    private readonly DateTime createdAt;
    private string _title = string.Empty;
    private string _article = string.Empty;
    private int _price;

    public static int CreatedCount => nextId;

    public int Id { get; }

    public required string Title
    {
        get => _title;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название товара обязательно.", nameof(value));

            _title = value.Trim();
        }
    }

    public required string Article
    {
        get => _article;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Артикул обязателен.", nameof(value));

            _article = value.Trim();
        }
    }

    public int Price
    {
        get => _price;
        set
        {
            if (value < 0 || value > MaxPrice)
                throw new ArgumentOutOfRangeException(nameof(value), $"Цена должна быть от 0 до {MaxPrice}.");

            _price = value;
        }
    }

    public bool IsBudget => Price < 25;
    public DateTime CreatedAt => createdAt;
    public string Status { get; private set; } = "В наличии";

    static Product()
    {
        CatalogStartedAt = DateTime.UtcNow;
    }

    [SetsRequiredMembers]
    public Product(string title, string article, int price)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название товара обязательно.", nameof(title));
        if (string.IsNullOrWhiteSpace(article))
            throw new ArgumentException("Артикул обязателен.", nameof(article));
        if (price < 0 || price > MaxPrice)
            throw new ArgumentOutOfRangeException(nameof(price), $"Цена должна быть от 0 до {MaxPrice}.");

        Title = title;
        Article = article;
        Price = price;
        createdAt = DateTime.Now;
        Id = checked(++nextId);
    }

    internal Product(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        Id = id;
        nextId = Math.Max(nextId, id);
        createdAt = DateTime.Now;
    }

    public void ChangeStatus(string newStatus)
    {
        EnsureStatus(newStatus);
        Status = newStatus.Trim();
    }

    private static void EnsureStatus(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !AllowedStatuses.Contains(value.Trim()))
            throw new ArgumentException("Недопустимый статус товара.", nameof(value));
    }

    public string GetInfo() => GetInfo(true);

    public string GetInfo(bool includePrice)
    {
        string info = $"ID: {Id}, товар: {Title}, артикул: {Article}, статус: {Status}";
        return includePrice ? $"{info}, цена: {Price}" : info;
    }
}
