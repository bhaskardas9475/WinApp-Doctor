namespace WinDoctor.src.models
{
    public class PrescriptionMedicineLine
    {
        public long? MedicineId { get; set; }

        public string MedicineName { get; set; } = string.Empty;

        public string Strength { get; set; } = string.Empty;

        public string Timing { get; set; } = string.Empty;

        public string Form { get; set; } = string.Empty;

        public string DosageInstruction { get; set; } = string.Empty;

        public string Comments { get; set; } = string.Empty;

        public string DisplayNameForPrint
        {
            get
            {
                var parts = new System.Collections.Generic.List<string>();

                if (!string.IsNullOrWhiteSpace(MedicineName))
                {
                    parts.Add(MedicineName.Trim());
                }

                if (!string.IsNullOrWhiteSpace(Strength))
                {
                    parts.Add($"Strength: {Strength.Trim()}");
                }

                if (!string.IsNullOrWhiteSpace(Timing))
                {
                    parts.Add($"Timing: {Timing.Trim()}");
                }

                if (!string.IsNullOrWhiteSpace(Form))
                {
                    parts.Add($"Form: {Form.Trim()}");
                }

                if (!string.IsNullOrWhiteSpace(DosageInstruction))
                {
                    parts.Add($"Dosage: {DosageInstruction.Trim()}");
                }

                return string.Join(" | ", parts);
            }
        }
    }
}
