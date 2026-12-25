namespace Task3
{
    public class Program
    {
        static void Main(string[] args)
        {
            Iperson student = new Student
            {
                name = "Alice",
                surname = "Johnson",
                subject = "Math",
                grade = "A"
            };
            
            Iperson teacher = new Teacher
            {
                teacherName = "Mr. Smith",
                teacherSurname = "Johnson",
                teacherSubject = "Math",
                teacherGrade = "A"
            };
           

            student.GetInfo();
            teacher.GetInfo();
        }
    }
    public interface Iperson
    {
        void GetInfo();
    }
    public class Student : Iperson
    {
        public string name { get; set; }
        public string surname { get; set; }
        public string subject { get; set; }
        public string grade { get; set; }
        public void GetInfo()
        {
            Console.WriteLine($"Student Info {name},{surname}, {subject}, {grade}");
        }
    }
    public class Teacher : Iperson
    {
        public string teacherName { get; set; }
        public string teacherSurname { get; set; }
        public string teacherSubject { get; set; }
        public string teacherGrade { get; set; }
        public void GetInfo()
        {
            Console.WriteLine($"Teacher Info {teacherName},{teacherSurname}, {teacherSubject}, {teacherGrade}");
        }
    }   
}
