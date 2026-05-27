namespace WinDoctor.src.models
{
    public class MedicalTest
    {
        public int SerialNumber { get; set; }

        public long Id { get; set; }

        public string TestName { get; set; } = string.Empty;

        public string Instruction { get; set; } = string.Empty;

        public string Urgency { get; set; } = string.Empty;

        public string SuggestionDisplay
        {
            get
            {
                var parts = new System.Collections.Generic.List<string> { TestName };

                if (!string.IsNullOrWhiteSpace(Urgency))
                {
                    parts.Add(Urgency.Trim());
                }

                return string.Join(" | ", parts);
            }
        }

        public override string ToString()
        {
            return SuggestionDisplay;
        }
    }
}
