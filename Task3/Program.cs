using System;
using System.Reflection;

class Program
{
    static void Main(string[] args)
    {
        
        Printer p = new Printer();
        p.Print("Hello Students");
        p.Print(2025);
        p.Print("Welcome", 3);

        Console.WriteLine("\n--- Teacher Polymorphism ---");

        Teacher nepali = new NepaliTeacher();
        nepali.Name = "Ram Sir";
        nepali.Teaching();
        nepali.SalaryInfo();

        Console.WriteLine();

        Teacher english = new EnglishTeacher();
        english.Name = "John Sir";
        english.Teaching();   
        english.SalaryInfo();
    }
}
