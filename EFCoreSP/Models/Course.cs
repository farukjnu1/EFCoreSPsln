namespace EFCoreSP.Models
{
    public class Course
    {
        public Course()
        {
            Students = new List<Student>();
        }

        public int CourseId { get; set; }
        public string CourseName { get; set; }

        public IList<Student> Students { get; set; }
    }
}
