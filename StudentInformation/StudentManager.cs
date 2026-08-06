using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInformation
{
    internal class StudentManager
    {
        private readonly List<Student> _students;

        public StudentManager()
        {
            _students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            _students.Add(student);
        }

        public List<Student> GetStudents()
        {
            return _students;
        }

        public Student? GetStudent(string name)
        {
            return _students.FirstOrDefault(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
