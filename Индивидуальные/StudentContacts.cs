#nullable enable

using System;

namespace IndividualWork;

public class StudentContacts
{
    // 1. Обычные (не nullable) свойства
    public string FullName { get; set; } = null!;
    public int Course { get; set; }
    public double AverageGrade { get; set; }

    // 2. Nullable-свойства
    public string? Email { get; set; }
    public int? DormRoom { get; set; }
    public double? Scholarship { get; set; }

    // 3. Вывод информации: для null — сообщение об отсутствии данных
    public void Print()
    {
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Курс: {Course}");
        Console.WriteLine($"Средний балл: {AverageGrade}");
        Console.WriteLine($"Почта: {Email ?? "данные отсутствуют"}");
        Console.WriteLine($"Комната: {DormRoom?.ToString() ?? "данные отсутствуют"}");
        Console.WriteLine($"Стипендия: {Scholarship?.ToString() ?? "данные отсутствуют"}");
    }

    // 4. Заполнение пустой почты через ??=
    public void EnsureEmail()
    {
        Email ??= "не указан";
    }

    // 5. Безопасное обращение через ?. и значение по умолчанию через ??
    public static string GetEmailOrDefault(StudentContacts? contacts)
    {
        return contacts?.Email ?? "нет данных";
    }

    // 6. Получение nullable-значения через ??
    public static double GetScholarshipOrDefault(StudentContacts contacts)
    {
        return contacts.Scholarship ?? 0;
    }

    // 7. Работа с nullable-ссылкой и ??
    public static int GetNameLength(StudentContacts? contacts)
    {
        return contacts?.FullName.Length ?? 0;
    }

    // 8. Подавление предупреждения: вы уверены, что FullName не null
    public int GetFullNameLength()
    {
        return FullName!.Length;
    }
}