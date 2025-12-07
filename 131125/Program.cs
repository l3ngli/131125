using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _211025
{
    internal class Program
    {
        class StudentManagementException : ApplicationException
        {
            public StudentManagementException() : base("Student management error") { }
            public StudentManagementException(string msg) : base(msg) { }
        }

        class InvalidGradeException : StudentManagementException
        {
            public InvalidGradeException() : base("Incorrect assessment") { }
        }

        class StudentNotFoundException : StudentManagementException
        {
            public StudentNotFoundException() : base("Student not found") { }
        }

        class InvalidStudentDataException : StudentManagementException
        {
            public InvalidStudentDataException() : base("Incorrect student data") { }
        }

        class GroupManagementException : ApplicationException
        {
            public GroupManagementException() : base("Group management error") { }
            public GroupManagementException(string msg) : base(msg) { }
        }

        class GroupFullException : GroupManagementException
        {
            public GroupFullException() : base("The group is full") { }
        }

        class InvalidGroupDataException : GroupManagementException
        {
            public InvalidGroupDataException() : base("Invalid group data") { }
        }

        class TransferFailedException : GroupManagementException
        {
            public TransferFailedException() : base("Student transfer error") { }
        }

        class Student
        {
            private static Random r = new Random();

            private string FirstName;
            private string SecondName;
            private string Patronymic;
            private string DateOfBirthday;
            private string Address;
            private string PhoneNumber;

            private List<int> tests = new List<int>();
            private List<int> coursework = new List<int>();
            private List<int> exams = new List<int>();

            public Student() { }

            public Student(string firstName, string secondName, string patronymic)
            {
                this.FirstName = firstName;
                this.SecondName = secondName;
                this.Patronymic = patronymic;
            }

            public Student(string firstName, string secondName, string patronymic, string dateOfBirth, string address, string phoneNumber)
                : this(firstName, secondName, patronymic)
            {
                this.DateOfBirthday = dateOfBirth;
                this.Address = address;
                this.PhoneNumber = phoneNumber;
            }

            public event Action LectureMissed;
            public event Action AutomatReceived;
            public event Action ScholarshipAwarded;

            public int GetAverageMark()
            {
                return r.Next(0, 12); 
            }

            public void CheckTime()
            {
                TimeSpan now = DateTime.Now.TimeOfDay;
                TimeSpan lectureTime = new TimeSpan(16, 45, 0);
                if (now > lectureTime)
                {
                    LectureMissed?.Invoke();
                }
            }

            public void ReceiveMark(int mark)
            {
                if (mark == 12)
                {
                    AutomatReceived?.Invoke();
                }

                if (GetAverageMark() >= 10)
                {
                    ScholarshipAwarded?.Invoke();
                }
            }

            public string GetFullName()
            {
                return $"{FirstName} {SecondName} {Patronymic}";
            }

            public void SetName(string firstName)
            {
                if (firstName == "")
                    throw new InvalidStudentDataException();
                this.FirstName = firstName;
            }
            public void SetSurname(string secondName) { 
                this.SecondName = secondName; 
            }
            public void SetPatronymic(string patronymic) { 
                this.Patronymic = patronymic; 
            }
            public void SetAddress(string address) { 
                this.Address = address; 
            }
            public void SetDateOfBirthday(string date) { 
                this.DateOfBirthday = date; 
            }
            public void SetPhoneNumber(string number) { 
                this.PhoneNumber = number; 
            }
            public string GetName() { 
                return FirstName; 
            }
            public string GetSurname() { 
                return SecondName; 
            }
            public string GetPatronymic() { 
                return Patronymic; 
            }
            public string GetAddress() { 
                return Address; 
            }
            public string GetDateOfBirthday() { 
                return DateOfBirthday; 
            }
            public string GetPhoneNumber() { 
                return PhoneNumber; 
            }
        }

        class Group
        {
            public string GroupName;
            public string Specialization;
            public int Course;
            public List<Student> Students;

            public event Action GroupPartyPlanned;
            public event Action SessionSurvived;

            public Group()
            {
                GroupName = "";
                Specialization = "";
                Course = 1;
                Students = new List<Student>();
            }

            public Group(List<Student> students)
            {
                GroupName = "p41";
                Specialization = "Software development";
                Course = 1;
                Students = new List<Student>(students);
            }

            public Group(Group other)
            {
                GroupName = other.GroupName;
                Specialization = other.Specialization;
                Course = other.Course;
                Students = new List<Student>(other.Students);
            }

            public void ShowStudents()
            {
                Console.WriteLine($"Group: {GroupName}, Specialization: {Specialization}");
                Console.WriteLine("Students:");
                for (int i = 0; i < Students.Count; i++)
                {
                    Student s = Students[i];
                    Console.WriteLine($"{i + 1}. {s.GetSurname()} {s.GetName()} {s.GetPatronymic()}");
                }
                Console.WriteLine();
            }

            public void AddStudent(Student s) => Students.Add(s);

            public void TransferStudent(Student s, Group newGroup)
            {
                if (Students.Contains(s))
                {
                    Students.Remove(s);
                    newGroup.AddStudent(s);
                }
            }

            public void RemoveFailedStudents()
            {
                for (int i = 0; i < Students.Count; i++)
                {
                    if (Students[i].GetAverageMark() < 7)
                    {
                        Students.RemoveAt(i);
                        i--;
                    }
                }
            }

            public void RemoveWorstStudent()
            {
                if (Students.Count == 0) return;
                int minIndex = 0;
                int minMark = Students[0].GetAverageMark();
                for (int i = 1; i < Students.Count; i++)
                {
                    int mark = Students[i].GetAverageMark();
                    if (mark < minMark)
                    {
                        minMark = mark;
                        minIndex = i;
                    }
                }
                Students.RemoveAt(minIndex);
            }

            public void CheckGroupPerformance()
            {
                bool allPassed = true;
                bool allExcellent = true;

                foreach (var s in Students)
                {
                    int mark = s.GetAverageMark();
                    if (mark < 7) allPassed = false;
                    if (mark < 12) allExcellent = false;
                }

                if (allPassed) SessionSurvived?.Invoke();
                if (allExcellent) GroupPartyPlanned?.Invoke();
            }
        }

        static public void Main()
        {
            Student s1 = new Student("Аліса", "Нелюб", "Олегівна");
            Student s2 = new Student("Аліса1", "Нелюб1", "Олегівна1");
            Student s3 = new Student("Аліса2", "Нелюб2", "Олегівна2");

            s1.LectureMissed += () => Console.WriteLine("Ой! Швидко вмикай онлайн-трансляцію!");
            s1.AutomatReceived += () => Console.WriteLine("Вітаю! Автомат! Святкуємо кавою!");
            s1.ScholarshipAwarded += () => Console.WriteLine("Вітаємо! Ви отримуєте стипендію!");

            s1.CheckTime();
            s1.ReceiveMark(12);

            Group g = new Group();
            g.GroupName = "P41";
            g.Specialization = "Software development";
            g.AddStudent(s1);
            g.AddStudent(s2);
            g.AddStudent(s3);

            g.GroupPartyPlanned += () => Console.WriteLine("Ура! Всі на відмінно! Піца на всіх!");
            g.SessionSurvived += () => Console.WriteLine("Ура, сесія позаду! Час на відпочинок у парку");
            g.CheckGroupPerformance();
        }
    }
}
