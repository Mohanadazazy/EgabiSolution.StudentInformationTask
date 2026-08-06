using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInformation
{
    internal static class StartupMenu
    {


        private static readonly StudentManager _studentManager = new StudentManager();

        

        public static void Menu()
        {
            int option;
            while (true)
            {
                option = MenuChoices();

                switch (option)
                {
                    case 1:
                        Student student = StudentAddMenu();
                        _studentManager.AddStudent(student);
                        Console.WriteLine("STUDENT ADDED SUCCESSFULLY");
                        break;
                    case 2:
                        PrintAllStudentsDetails(_studentManager.GetStudents());
                        break;
                    case 3:
                        string name;
                        Console.Clear();
                        Console.WriteLine("=====================================");
                        Console.WriteLine("        SEARCH BY STUDENT NAME       ");
                        Console.WriteLine("=====================================");
                        Console.WriteLine("Please Enter Student Name : ");
                        name = Console.ReadLine()!;
                        PrintStudentDetailsByName(_studentManager.GetStudent(name));
                        break;
                    case 0:
                        return;

                    default:
                        Console.WriteLine("You Enter Wrong Option, Please Try Again");
                        break;
                }
            }
        }


        private static int MenuChoices()
        {
            int choice;
            Console.WriteLine("=====================================");
            Console.WriteLine("      STUDENT MANAGEMENT SYSTEM      ");
            Console.WriteLine("=====================================");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search Student by Name");
            Console.WriteLine("0. Exit");
            Console.WriteLine("=====================================");

            do
            {
                Console.Write("Please select an option: ");

            } while (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 3);

            return choice;
        }

        private static Student StudentAddMenu()
        {
            string name;
            int age;
            string faculty;
            double gpa;

            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("      STUDENT MANAGEMENT SYSTEM      ");
            Console.WriteLine("=====================================");
            Console.WriteLine("=====================================");
            Console.WriteLine("       ADD STUDENT INFORMATION       ");
            Console.WriteLine("=====================================");

            GetNameAndValidateIt(out name);
            GetAgeAndValidateIt(out age);
            GetFacultyAndValidateIt(out faculty);
            GetGpaAndValidateIt(out gpa);

            Student student = new Student()
            {
                Name = name,
                Age = age,
                Faculty = faculty,
                GPA = gpa
            };
            return student;
        }
        private static void GetNameAndValidateIt(out string name)
        {
            do
            {
                Console.WriteLine("Please Enter Your Name : ");
                name = Console.ReadLine()!;
            } while (string.IsNullOrWhiteSpace(name));
        }
        private static void GetAgeAndValidateIt(out int age)
        {
            do
            {
                Console.WriteLine("Please Enter Your Age : ");

            } while (!int.TryParse(Console.ReadLine(), out age) || age < 1 || age > 100);
        }

        private static void GetFacultyAndValidateIt(out string faculty)
        {
            do
            {
                Console.WriteLine("Please Enter Your Faculty Name : ");
                faculty = Console.ReadLine()!;
            } while (string.IsNullOrWhiteSpace(faculty));
        }

        private static void GetGpaAndValidateIt(out double gpa)
        {
            do
            {
                Console.WriteLine("Please Enter Your GPA : ");

            } while (!double.TryParse(Console.ReadLine(), out gpa) || gpa <= 0 || gpa > 4);
        }


        private static void PrintAllStudentsDetails(List<Student> students)
        {
            Console.Clear();
            if(!students.Any())
            {
                Console.WriteLine("=====================================");
                Console.WriteLine("         NO STUDENTS FOUND           ");
                Console.WriteLine("=====================================");
                return;
            }    
            int counter = 0;
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("        ALL STUDENTS DETAILS         ");
            Console.WriteLine("=====================================");
            foreach (Student student in students)
            {
                Console.WriteLine("=====================================");
                Console.WriteLine($"Student NO : {++counter}            ");
                Console.WriteLine($"Student Name : {student.Name}       ");
                Console.WriteLine($"Student Age : {student.Age}         ");
                Console.WriteLine($"Student Faculty : {student.Faculty} ");
                Console.WriteLine($"Student GPA : {student.GPA}         ");
            }

        }

        private static void PrintStudentDetailsByName(Student? student)
        {
            
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("        ALL STUDENT DETAILS         ");
            Console.WriteLine("=====================================");
            
            if(student == null)
                Console.WriteLine("Student Is Not Found!!!");
            else
            {
                Console.WriteLine("=====================================");
                Console.WriteLine($"Student Name : {student.Name}       ");
                Console.WriteLine($"Student Age : {student.Age}         ");
                Console.WriteLine($"Student Faculty : {student.Faculty} ");
                Console.WriteLine($"Student GPA : {student.GPA}         ");
                Console.WriteLine("=====================================");
            }
        }
    }
}
