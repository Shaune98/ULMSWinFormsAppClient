namespace ULMSWinFormsApp.Models
{
    public class Enrollment
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public string Semester { get; set; }

        // Validation method
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(StudentId))
                return false;

            if (string.IsNullOrWhiteSpace(StudentName))
                return false;

            if (string.IsNullOrWhiteSpace(CourseName))
                return false;

            if (string.IsNullOrWhiteSpace(Semester))
                return false;

            return true;
        }
    }
}