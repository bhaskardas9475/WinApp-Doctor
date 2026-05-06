using System;

namespace WinDoctor.src.models
{
    public class Patient
    {
        public int SerialNumber { get; set; }

        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public DateTimeOffset Dob { get; set; }

        public double WeightKg { get; set; }

        public string KnownAllergies { get; set; } = string.Empty;

        public string Comments { get; set; } = string.Empty;

        public string DobDisplay => Dob.ToString("dd MMM yyyy");
    }
}
