namespace ULMSWinFormsApp.Models
{
    public class MarkRecord
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public double Subject1 { get; set; }
        public double Subject2 { get; set; }
        public double Subject3 { get; set; }
        public double Average { get; set; }
        public string ResultStatus { get; set; }

        // Check if marks are within valid range
        public bool MarksAreValid()
        {
            if (Subject1 < 0 || Subject1 > 100)
                return false;

            if (Subject2 < 0 || Subject2 > 100)
                return false;

            if (Subject3 < 0 || Subject3 > 100)
                return false;

            return true;
        }

        // Check if all fields are filled
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(StudentId))
                return false;

            if (string.IsNullOrWhiteSpace(StudentName))
                return false;

            if (!MarksAreValid())
                return false;

            return true;
        }
    }
}