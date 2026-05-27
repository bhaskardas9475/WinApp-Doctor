using System.Collections.Generic;

namespace WinDoctor.src.models
{
    public class PrescriptionDetails
    {
        public Prescription Header { get; set; } = new();

        public List<PrescriptionMedicineLine> Medicines { get; set; } = [];

        public List<PrescriptionTestLine> Tests { get; set; } = [];
    }
}
