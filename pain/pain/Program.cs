using System;

namespace pain
{
    class StudentManagementException : ApplicationException
    {
        public string StudentName { get; set; }
        public StudentManagementException(string message, string studentName = "unknown") : base(message)
        {
            StudentName = studentName;
        }
    }

    class InvalidGradeException : StudentManagementException
    {
        public InvalidGradeException(string message, string studentName = "unknown") : base(message, studentName) { }
    }

    class Student
    {
        string lastName;
        string firstName;
        string middleName;
        string birthDate;
        string address;
        string phone;
        string grades;

        public Student()
        {
            lastName = "unknown";
            firstName = "unknown";
            middleName = "unknown";
            birthDate = "unknown";
            address = "unknown";
            phone = "unknown";
            grades = "none";
        }

        public Student(string lastName, string firstName, string middleName) : this()
        {
            this.lastName = lastName;
            this.firstName = firstName;
            this.middleName = middleName;
        }

        public Student(string lastName, string firstName, string middleName, string birthDate, string address, string phone)
            : this(lastName, firstName, middleName)
        {
            this.birthDate = birthDate;
            this.address = address;
            this.phone = phone;
        }

        public void SetGrades(string grades)
        {
            try
            {
                if (grades == null || grades == "")
                    throw new InvalidGradeException("grades cannot be empty", lastName);

                string[] parts = grades.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    string trimmed = "";
                    for (int j = 0; j < parts[i].Length; j++)
                    {
                        if (parts[i][j] != ' ')
                            trimmed += parts[i][j];
                    }

                    int val = 0;
                    bool valid = true;

                    for (int k = 0; k < trimmed.Length; k++)
                    {
                        if (trimmed[k] < '0' || trimmed[k] > '9')
                        {
                            valid = false;
                            break;
                        }
                        val = val * 10 + (trimmed[k] - '0');
                    }

                    if (!valid)
                        throw new InvalidGradeException("grade must be a number", lastName);

                    if (val < 1 || val > 5)
                        throw new InvalidGradeException("grade must be from 1 to 5", lastName);
                }
                this.grades = grades;
            }
            catch (InvalidGradeException ex)
            {
                Console.WriteLine("an error occurred " + ex.Message + " student " + ex.StudentName);
            }
            finally
            {
                Console.WriteLine("finally");
            }
        }

        private double GetAverageGrade()
        {
            if (grades == null || grades == "none")
                return 0;

            string[] parts = grades.Split(',');
            double sum = 0;
            int count = 0;

            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = "";
                for (int j = 0; j < parts[i].Length; j++)
                {
                    if (parts[i][j] != ' ')
                        trimmed += parts[i][j];
                }

                int val = 0;
                for (int k = 0; k < trimmed.Length; k++)
                {
                    val = val * 10 + (trimmed[k] - '0');
                }

                sum += val;
                count++;
            }

            if (count == 0) return 0;
            return sum / count;
        }

        public override string ToString()
        {
            return "student " + lastName + " " + firstName;
        }

        public static bool operator ==(Student s1, Student s2)
        {
            if (ReferenceEquals(s1, s2)) return true;
            if ((object)s1 == null || (object)s2 == null) return false;
            return s1.GetAverageGrade() == s2.GetAverageGrade();
        }

        public static bool operator !=(Student s1, Student s2)
        {
            return !(s1 == s2);
        }

        public static bool operator true(Student s)
        {
            return s.GetAverageGrade() >= 4;
        }

        public static bool operator false(Student s)
        {
            return s.GetAverageGrade() < 4;
        }

        public override bool Equals(object obj)
        {
            if (obj is Student)
                return this == (Student)obj;
            return false;
        }

        public override int GetHashCode()
        {
            return (int)GetAverageGrade();
        }
    }

    class Group
    {
        string name;
        Student[] students;
        int count;

        public Group(string name, int size)
        {
            this.name = name;
            students = new Student[size];
            count = 0;
        }

        public void AddStudent(Student s)
        {
            if (count < students.Length)
            {
                students[count] = s;
                count++;
            }
            else
            {
                Console.WriteLine("group is full");
            }
        }

        public int GetCount()
        {
            return count;
        }

        public static bool operator ==(Group g1, Group g2)
        {
            if (ReferenceEquals(g1, g2)) return true;
            if ((object)g1 == null || (object)g2 == null) return false;
            return g1.count == g2.count;
        }

        public static bool operator !=(Group g1, Group g2)
        {
            return !(g1 == g2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Group)
                return this == (Group)obj;
            return false;
        }

        public override int GetHashCode()
        {
            return count;
        }

        public override string ToString()
        {
            return "group " + name + " (" + count + " students)";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Ivanenko", "Olena", "Petrivna", "12.05.2003", "Kyiv", "+380111111");
            Student s2 = new Student("Petrenko", "Ihor", "Mykolayovych", "10.10.2003", "Lviv", "+380222222");

            s1.SetGrades("5, 4, 5, 3, 4");
            s2.SetGrades("5, 5, 4, 4, 5");

            Console.WriteLine(s1 == s2);
            Console.WriteLine(s1 != s2);

            if (s1)
                Console.WriteLine("true");
            else
                Console.WriteLine("false");

            Group g1 = new Group("A", 3);
            Group g2 = new Group("B", 3);
            g1.AddStudent(s1);
            g2.AddStudent(s1);
            g2.AddStudent(s2);

            Console.WriteLine(g1 == g2);
            Console.WriteLine(g1 != g2);
        }
    }
}
