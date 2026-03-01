using ModelFirst.Data.DAL;
using ModelFirst.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataAccess _dataAccess = new DataAccess();
            ConsoleKey menuOption = ConsoleKey.X;

            while (menuOption != ConsoleKey.C)
            {
                Console.WriteLine();


                Console.WriteLine("Please select option to continue");

                Console.WriteLine("A: Get All");
                Console.WriteLine("B: Insert");
                Console.WriteLine("C: Exit");

                menuOption = Console.ReadKey().Key;

                switch (menuOption)
                {
                    case ConsoleKey.A:
                        var students = _dataAccess.GetAllStudents();
                        Console.WriteLine("\nStudents List");

                        foreach (var student in students)
                        {
                            Console.WriteLine("Id: " + student.Id + "Name: " + student.Name + "Age: " + student.Age);
                        }
                        break;
                    case ConsoleKey.B:
                        Console.WriteLine("\nEnter name");
                        var name = Console.ReadLine();

                        Console.WriteLine("\nEnter age");
                        int.TryParse(Console.ReadLine(), out int age);

                        var newStudent = new Student()
                        {
                            Name = name,
                            Age = age
                        };
                        _dataAccess.InsertStudent(newStudent);
                        Console.WriteLine("Insert Successful");
                        break;
                    case ConsoleKey.C:
                        break;
                }
            }
        }
    }
}
