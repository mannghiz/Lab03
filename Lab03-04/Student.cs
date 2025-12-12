using System;

namespace Lab03_04 // Namespace chuẩn theo tên Project của bạn
{
    public class Student
    {
        public string StudentID { get; set; }
        public string FullName { get; set; }
        public string Faculty { get; set; }
        public float AverageScore { get; set; }

        public Student() { }

        public Student(string id, string name, string faculty, float score)
        {
            StudentID = id;
            FullName = name;
            Faculty = faculty;
            AverageScore = score;
        }
    }
}