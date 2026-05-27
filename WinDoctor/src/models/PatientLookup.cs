namespace WinDoctor.src.models
{
    public class PatientLookup
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

        public string Display => $"{Name} ({Mobile})";

        public override string ToString()
        {
            return Display;
        }
    }
}
