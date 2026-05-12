namespace WinDoctor.src.models
{
    public class MedicalTest
    {
        public int SerialNumber { get; set; }

        public long Id { get; set; }

        public string TestName { get; set; } = string.Empty;

        public string Instruction { get; set; } = string.Empty;

        public string Urgency { get; set; } = string.Empty;
    }
}
