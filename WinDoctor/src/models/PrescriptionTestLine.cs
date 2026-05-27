namespace WinDoctor.src.models
{
    public class PrescriptionTestLine
    {
        public long? TestId { get; set; }

        public string TestName { get; set; } = string.Empty;

        public string Instruction { get; set; } = string.Empty;

        public string Urgency { get; set; } = string.Empty;

        public string Comments { get; set; } = string.Empty;

        public string DisplayNameForPrint
        {
            get
            {
                var parts = new System.Collections.Generic.List<string>();

                if (!string.IsNullOrWhiteSpace(TestName))
                {
                    parts.Add(TestName.Trim());
                }

                if (!string.IsNullOrWhiteSpace(Urgency))
                {
                    parts.Add($"Urgency: {Urgency.Trim()}");
                }

                if (!string.IsNullOrWhiteSpace(Instruction))
                {
                    parts.Add($"Instruction: {Instruction.Trim()}");
                }

                return string.Join(" | ", parts);
            }
        }
    }
}
