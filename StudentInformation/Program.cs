namespace StudentInformation
{
    internal class Program
    {
        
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

            } while (!int.TryParse(Console.ReadLine(), out age) || age < 1 || age > 100 );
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

            } while (!double.TryParse(Console.ReadLine(), out gpa) || gpa <= 0  || gpa > 4);
        }

        private static void PrintStudentDetails(Student student)
        {
            Console.WriteLine($"Student Name : {student.Name}");
            Console.WriteLine($"Student Age : {student.Age}");
            Console.WriteLine($"Student Faculty : {student.Faculty}");
            Console.WriteLine($"Student GPA : {student.GPA}");
;       }

        private static void PrintUserGrade(double gpa)
        {
            
            if(gpa >= 3.4)
            {
                Console.WriteLine("Your Grade : Excellent");
            }
            else if(gpa < 3.4 && gpa >= 2.8)
            {
                Console.WriteLine("Your Grade : Very Good");
            }
            else if(gpa < 2.8 && gpa >= 2.4)
            {
                Console.WriteLine("Your Grade : Good");
            }
            else if(gpa < 2.4 && gpa >= 2)
            {
                Console.WriteLine("Your Grade : Pass");
            }
            else
            {
                Console.WriteLine("Fail");
            }
        }
        static void Main(string[] args)
        {
            string name;
            int age;
            string faculty;
            double gpa;

            GetNameAndValidateIt(out name);

            GetAgeAndValidateIt(out age);

            GetFacultyAndValidateIt(out faculty);

            GetGpaAndValidateIt(out gpa);

            // Convert To Struct
            Student student = new Student()
            {
                Name = name,
                Age = age,
                Faculty = faculty,
                GPA = gpa
            };


            PrintStudentDetails(student);

            PrintUserGrade(student.GPA);


        }
    }
    struct Student
    {
        public string Name { get; set; }

        public int Age { get; set; }

        public string Faculty { get; set; }

        public double GPA { get; set; }
    }
}
