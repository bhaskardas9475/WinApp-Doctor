namespace WinDoctor.src.models
{
    public class Medicine
    {
        public int SerialNumber { get; set; }

        public long Id { get; set; }

        public string DrugName { get; set; } = string.Empty;

        public string Strength { get; set; } = string.Empty;

        public string Timing { get; set; } = string.Empty;

        public string Form { get; set; } = string.Empty;

        public string DosageInstruction { get; set; } = string.Empty;

        public string SuggestionDisplay
        {
            get
            {
                var parts = new System.Collections.Generic.List<string> { DrugName };

                if (!string.IsNullOrWhiteSpace(Strength))
                {
                    parts.Add(Strength.Trim());
                }

                if (!string.IsNullOrWhiteSpace(Form))
                {
                    parts.Add(Form.Trim());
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
