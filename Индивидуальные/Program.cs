#nullable enable

using System;
using StudentId = System.Int32;   // ответ 8
using static System.Math;         // ответ 9

namespace IndividualWork;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Задание 1: StudentContacts ===");

        StudentContacts student = new()
        {
            FullName = "Иван Петров",
            Course = 2,
            AverageGrade = 4.5
            // Email, DormRoom, Scholarship не заданы -> null
        };

        Console.WriteLine("Print() при незаданных nullable-свойствах:");
        student.Print();

        Console.WriteLine();
        Console.WriteLine("GetEmailOrDefault(null) = \"" + StudentContacts.GetEmailOrDefault(null) + "\"");
        Console.WriteLine("GetScholarshipOrDefault(student) = " + StudentContacts.GetScholarshipOrDefault(student));
        Console.WriteLine("GetNameLength(null) = " + StudentContacts.GetNameLength(null));
        Console.WriteLine("GetFullNameLength() = " + student.GetFullNameLength());

        student.EnsureEmail();
        Console.WriteLine("После первого EnsureEmail(): Email = \"" + student.Email + "\"");
        student.Email = "a@b.ru";
        student.EnsureEmail();
        Console.WriteLine("EnsureEmail() не перезаписывает существующую почту: \"" + student.Email + "\"");

        Console.WriteLine();
        Console.WriteLine("=== Задание 2: ответы одной строкой ===");

        // 1) Подавить предупреждение о возможном null
        string? maybeNull = "Анна";
        string name = maybeNull!;
        Console.WriteLine("1) maybeNull! = " + name);

        // 2) Nullable-переменная для номера комнаты
        int? dormRoom = null;
        Console.WriteLine("2) int? dormRoom = null -> " + (dormRoom?.ToString() ?? "null"));

        // 3) Проверить, что nullable-значение содержит данные
        dormRoom = 205;
        Console.WriteLine("3) dormRoom.HasValue = " + dormRoom.HasValue);

        // 4) Безопасно получить int из int?, подставив 0 при null
        int? emptyRoom = null;
        Console.WriteLine("4) emptyRoom ?? 0 = " + (emptyRoom ?? 0));

        // 5) Безопасно прочитать Email объекта, который может быть null
        StudentContacts? maybeStudent = null;
        string? readEmail = maybeStudent?.Email;
        Console.WriteLine("5) maybeStudent?.Email = " + (readEmail ?? "null"));

        // 6) Подставить «нет почты», если Email == null
        string? email = null;
        Console.WriteLine("6) email ?? \"нет почты\" = " + (email ?? "нет почты"));

        // 7) Присвоить почте значение, только если она сейчас null
        email ??= "не указан";
        Console.WriteLine("7) после email ??= \"не указан\": " + email);

        // 8) Псевдоним StudentId (using наверху)
        StudentId id = 7;
        Console.WriteLine("8) StudentId id = " + id);

        // 9) Статический импорт Math (using наверху)
        Console.WriteLine("9) Sqrt(16) = " + Sqrt(16));

        // 10) Вызов конструктора базового Student с параметром fullName
        // 11) Порядок: сначала базовый конструктор, затем производный
        DerivedStudent derivedStudent = new("Мария Смирнова", "ГР-101");
        Console.WriteLine("10, 11) DerivedStudent (: base(fullName)): FullName = " +
                          derivedStudent.FullName + ", группа = " + derivedStudent.Group);
    }
}

// 10) : base(fullName) — вызов конструктора базового класса.
// 11) Сначала выполняется конструктор базового Student, затем тело DerivedStudent.
public class Student
{
    public string FullName { get; }

    public Student(string fullName)
    {
        FullName = fullName;
        Console.WriteLine("    [порядок] конструктор базового Student выполнен, FullName = " + FullName);
    }
}

public class DerivedStudent : Student
{
    public string Group { get; }

    public DerivedStudent(string fullName, string group) : base(fullName)
    {
        // FullName уже задано базовым конструктором — он выполнился первым.
        Group = group;
        Console.WriteLine("    [порядок] затем конструктор DerivedStudent, группа = " + Group);
    }
}