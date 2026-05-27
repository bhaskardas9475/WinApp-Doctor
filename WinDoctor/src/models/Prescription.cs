using System;

namespace WinDoctor.src.models
{
    public class Prescription
    {
        public int SerialNumber { get; set; }

        public long Id { get; set; }

        public long PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string PatientMobile { get; set; } = string.Empty;

        public string PatientDisplay => string.IsNullOrWhiteSpace(PatientMobile)
            ? PatientName
            : $"{PatientName} ({PatientMobile})";

        public string BloodPressure { get; set; } = string.Empty;

        public string Pulse { get; set; } = string.Empty;

        public string Temperature { get; set; } = string.Empty;

        public string ChiefComplaints { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public string CreatedAtDisplay => CreatedAt.ToString("dd MMM yyyy hh:mm tt");

        public int MedicinesCount { get; set; }

        public int TestsCount { get; set; }
    }
}
