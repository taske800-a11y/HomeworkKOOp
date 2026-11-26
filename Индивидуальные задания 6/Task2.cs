using StudentId = System.Int32;
using static System.Math;

#nullable enable

public class Student
{
    public string FullName { get; }
    public string? Email { get; set; }

    public Student(string fullName)
    {
        FullName = fullName;
        Console.WriteLine("   [Student] конструктор базового класса");
    }
}

public class GraduateStudent : Student
{
    public GraduateStudent(string fullName) : base(fullName) { }
}

public class LoggedGraduateStudent : Student
{
    public LoggedGraduateStudent(string fullName) : base(fullName)
    {
        Console.WriteLine("   [LoggedGraduateStudent] конструктор производного класса");
    }
}

class Program
{
    static void Main()
    {
        string? maybeNull = null;
        string name = maybeNull!;
        Console.WriteLine($"1. name после maybeNull!: {name ?? "null"}");

        int? room = null;
        Console.WriteLine($"2. room = null, HasValue: {room.HasValue}");

        room = 214;
        if (room.HasValue) { Console.WriteLine($"3. В room есть значение: {room.Value}"); }

        int value = room ?? 0;
        Console.WriteLine($"4. value = {value}");

        Student? student = null;
        string? email = student?.Email;
        Console.WriteLine($"5. student?.Email при student == null: {email ?? "null"}");

        student = new Student("Анна Петрова");
        string emailOrDefault = student.Email ?? "нет почты";
        Console.WriteLine($"6. Email ?? \"нет почты\": {emailOrDefault}");

        email ??= "нет почты";
        Console.WriteLine($"7. email после ??=: {email}");

        StudentId id = 42;
        Console.WriteLine($"8. StudentId id = {id}, тип: {id.GetType().Name}");

        Console.WriteLine($"9. Sqrt(16) без имени класса Math: {Sqrt(16)}");

        Console.WriteLine("10. Конструктор базового класса вызывается через : base(fullName)");
        GraduateStudent graduate = new GraduateStudent("Иван Сидоров");
        Console.WriteLine($"    Создан: {graduate.FullName}");

        Console.WriteLine("11. Порядок вызова конструкторов:");
        LoggedGraduateStudent logged = new LoggedGraduateStudent("Мария Орлова");
        Console.WriteLine("    Сначала конструктор базового класса, затем конструктор производного.");
    }
}
