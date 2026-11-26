#nullable enable

public class StudentContacts
{
    public string FullName { get; set; } = null!;
    public int Course { get; set; }
    public double AverageGrade { get; set; }

    public string? Email { get; set; }
    public int? DormRoom { get; set; }
    public double? Scholarship { get; set; }

    public void Print()
    {
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Курс: {Course}");
        Console.WriteLine($"Средний балл: {AverageGrade}");
        Console.WriteLine($"Почта: {Email ?? "данные отсутствуют"}");
        Console.WriteLine($"Комната в общежитии: {DormRoom?.ToString() ?? "данные отсутствуют"}");
        Console.WriteLine($"Стипендия: {Scholarship?.ToString() ?? "данные отсутствуют"}");
    }

    public void EnsureEmail()
    {
        Email ??= "не указан";
    }

    public static string GetEmailOrDefault(StudentContacts? contacts)
    {
        return contacts?.Email ?? "нет данных";
    }

    public static double GetScholarshipOrDefault(StudentContacts contacts)
    {
        return contacts.Scholarship ?? 0;
    }

    public static int GetNameLength(StudentContacts? contacts)
    {
        return contacts?.FullName.Length ?? 0;
    }

    public int GetFullNameLength()
    {
        return FullName!.Length;
    }
}

class Program
{
    static void Main()
    {
        StudentContacts student = new StudentContacts
        {
            FullName = "Анна Петрова",
            Course = 2,
            AverageGrade = 4.6
        };

        Console.WriteLine("--- Print: nullable-свойства пусты ---");
        student.Print();

        Console.WriteLine();
        Console.WriteLine("--- EnsureEmail ---");
        student.EnsureEmail();
        Console.WriteLine($"После первого вызова: {student.Email}");
        student.Email = "anna@mail.ru";
        student.EnsureEmail();
        Console.WriteLine($"После второго вызова при заданной почте: {student.Email}");

        Console.WriteLine();
        Console.WriteLine("--- Значения по умолчанию ---");
        Console.WriteLine($"GetEmailOrDefault(null): {StudentContacts.GetEmailOrDefault(null)}");
        Console.WriteLine($"GetEmailOrDefault(student): {StudentContacts.GetEmailOrDefault(student)}");
        Console.WriteLine($"GetScholarshipOrDefault без стипендии: {StudentContacts.GetScholarshipOrDefault(student)}");
        student.Scholarship = 2500.5;
        Console.WriteLine($"GetScholarshipOrDefault со стипендией: {StudentContacts.GetScholarshipOrDefault(student)}");
        Console.WriteLine($"GetNameLength(null): {StudentContacts.GetNameLength(null)}");
        Console.WriteLine($"GetNameLength(student): {StudentContacts.GetNameLength(student)}");
        Console.WriteLine($"GetFullNameLength: {student.GetFullNameLength()}");

        student.DormRoom = null;
        Console.WriteLine($"DormRoom после присваивания null: {student.DormRoom?.ToString() ?? "данные отсутствуют"}");

        Console.WriteLine();
        Console.WriteLine("--- null! во время выполнения ---");
        StudentContacts broken = new StudentContacts();
        try
        {
            Console.WriteLine(broken.GetFullNameLength());
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"FullName = null!: {ex.GetType().Name}");
        }

        Console.WriteLine();
        Console.WriteLine("--- #nullable disable ---");
        ShowNullableDisable();
    }

    static void ShowNullableDisable()
    {
        StudentContacts student = new StudentContacts();

        student.FullName = null;

#nullable disable
        student.FullName = null;
        string oldStyle = null;
        string email = student.Email;
        Console.WriteLine($"oldStyle: {oldStyle ?? "null"}, email: {email ?? "null"}");
#nullable enable
    }
}
