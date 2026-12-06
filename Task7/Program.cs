using System;

struct Student
{
    public string FullName;
    public int Group;
    public int[] Grades;

    public double Average()
    {
        int sum = 0;
        for (int i = 0; i < Grades.Length; i++)
            sum += Grades[i];
        return (double)sum / Grades.Length;
    }
}

class Program
{
    static int ReadInt(string prompt)
    {
        int val;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out val))
            Console.Write("Сан енгізіңіз: ");
        return val;
    }

    static void PrintTable(Student[] arr, string title)
    {
        Console.WriteLine($"\n--- {title} ---");
        Console.WriteLine($"{"Аты-жөні",-25} {"Топ",-10} {"Бағалар",-20} {"Орта балл",-10}");
        for (int i = 0; i < arr.Length; i++)
        {
            string g = string.Join(" ", arr[i].Grades);
            Console.WriteLine($"{arr[i].FullName,-25} {arr[i].Group,-10} {g,-20} {arr[i].Average():F2,-10}");
        }
    }

    static void Main()
    {
        Student[] students = new Student[5];

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"\n{i + 1}-студент:");
            if (i == 0)
            {
                Console.Write("Өз аты-жөніңіз: ");
                students[i].FullName = Console.ReadLine() ?? "";
                students[i].Group = ReadInt("Өз тобыңыз (сан): ");
            }
            else
            {
                Console.Write("Аты-жөні: ");
                students[i].FullName = Console.ReadLine() ?? "";
                students[i].Group = ReadInt("Топ нөмірі: ");
            }

            students[i].Grades = new int[5];
            for (int j = 0; j < 5; j++)
                students[i].Grades[j] = ReadInt($"{j + 1}-баға: ");
        }

        PrintTable(students, "Барлық студенттер");

        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - 1 - i; j++)
            {
                if (students[j].Group > students[j + 1].Group)
                {
                    Student temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }

        PrintTable(students, "Топ нөмірі бойынша сұрыпталған");

        Console.WriteLine("\n--- Іздеу (орта баллы > 4.0) ---");
        bool found = false;
        for (int i = 0; i < students.Length; i++)
        {
            if (students[i].Average() > 4.0)
            {
                Console.WriteLine($"{students[i].FullName} | Топ: {students[i].Group} | Орта балл: {students[i].Average():F2}");
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("табылмады");
    }
}