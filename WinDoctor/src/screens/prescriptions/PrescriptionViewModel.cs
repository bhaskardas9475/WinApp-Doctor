using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.prescriptions
{
    public partial class PrescriptionViewModel : ObservableObject
    {
        private readonly PrescriptionRepository _repository = new();
        private long? _editingPrescriptionId;
        private long? _selectedPatientId;
        private long? _selectedPatientFilterId;

        public ObservableCollection<Prescription> Prescriptions { get; } = new();
        public ObservableCollection<PrescriptionMedicineLine> RxMedicines { get; } = new();
        public ObservableCollection<PrescriptionTestLine> RxTests { get; } = new();
        public ObservableCollection<PatientLookup> PatientSuggestions { get; } = new();
        public ObservableCollection<PatientLookup> FilterPatientSuggestions { get; } = new();
        public ObservableCollection<Medicine> MedicineSuggestions { get; } = new();
        public ObservableCollection<MedicalTest> TestSuggestions { get; } = new();

        [ObservableProperty]
        private string _patientName = string.Empty;

        [ObservableProperty]
        private string _bloodPressure = string.Empty;

        [ObservableProperty]
        private string _pulse = string.Empty;

        [ObservableProperty]
        private string _temperature = string.Empty;

        [ObservableProperty]
        private string _chiefComplaints = string.Empty;

        [ObservableProperty]
        private string _diagnosis = string.Empty;

        [ObservableProperty]
        private string _patientFilterText = string.Empty;

        [ObservableProperty]
        private bool _isEditing;

        public string PrimaryButtonText => IsEditing ? "Update Prescription" : "Create Prescription";

        public PrescriptionViewModel()
        {
            AddMedicineLine();
            AddTestLine();
            LoadPrescriptions();
            UpdatePatientSuggestions(string.Empty);
            UpdateFilterPatientSuggestions(string.Empty);
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(PatientName))
            {
                return "Patient name is required.";
            }

            if (!TryResolveSelectedPatientId())
            {
                return "Select a patient from suggestions.";
            }

            if (RxMedicines.All(x => string.IsNullOrWhiteSpace(x.MedicineName)) &&
                RxTests.All(x => string.IsNullOrWhiteSpace(x.TestName)))
            {
                return "Add at least one medicine or one test.";
            }

            return null;
        }

        public void SavePrescription()
        {
            var details = BuildPrescriptionDetails();

            if (IsEditing && _editingPrescriptionId.HasValue)
            {
                details.Header.Id = _editingPrescriptionId.Value;
                _repository.UpdatePrescription(details);
            }
            else
            {
                details.Header.CreatedAt = DateTimeOffset.Now;
                _repository.AddPrescription(details);
            }

            CancelEdit();
            LoadPrescriptions();
        }

        public void EditPrescription(long prescriptionId)
        {
            var details = _repository.GetPrescriptionDetails(prescriptionId);
            if (details is null)
            {
                return;
            }

            _editingPrescriptionId = details.Header.Id;
            _selectedPatientId = details.Header.PatientId;
            PatientName = details.Header.PatientDisplay;
            BloodPressure = details.Header.BloodPressure;
            Pulse = details.Header.Pulse;
            Temperature = details.Header.Temperature;
            ChiefComplaints = details.Header.ChiefComplaints;
            Diagnosis = details.Header.Diagnosis;

            RxMedicines.Clear();
            foreach (var medicine in details.Medicines)
            {
                RxMedicines.Add(medicine);
            }

            RxTests.Clear();
            foreach (var test in details.Tests)
            {
                RxTests.Add(test);
            }

            if (RxMedicines.Count == 0)
            {
                AddMedicineLine();
            }

            if (RxTests.Count == 0)
            {
                AddTestLine();
            }

            IsEditing = true;
        }

        public void ClonePrescription(long prescriptionId)
        {
            var details = _repository.GetPrescriptionDetails(prescriptionId);
            if (details is null)
            {
                return;
            }

            _editingPrescriptionId = null;
            _selectedPatientId = details.Header.PatientId;
            PatientName = details.Header.PatientDisplay;
            BloodPressure = details.Header.BloodPressure;
            Pulse = details.Header.Pulse;
            Temperature = details.Header.Temperature;
            ChiefComplaints = details.Header.ChiefComplaints;
            Diagnosis = details.Header.Diagnosis;

            RxMedicines.Clear();
            foreach (var medicine in details.Medicines)
            {
                RxMedicines.Add(new PrescriptionMedicineLine
                {
                    MedicineName = medicine.MedicineName,
                    Comments = medicine.Comments
                });
            }

            RxTests.Clear();
            foreach (var test in details.Tests)
            {
                RxTests.Add(new PrescriptionTestLine
                {
                    TestName = test.TestName,
                    Comments = test.Comments
                });
            }

            if (RxMedicines.Count == 0)
            {
                AddMedicineLine();
            }

            if (RxTests.Count == 0)
            {
                AddTestLine();
            }

            IsEditing = false;
        }

        public void DeletePrescription(long prescriptionId)
        {
            _repository.DeletePrescription(prescriptionId);
            LoadPrescriptions();

            if (_editingPrescriptionId == prescriptionId)
            {
                CancelEdit();
            }
        }

        public void CancelEdit()
        {
            _editingPrescriptionId = null;
            _selectedPatientId = null;
            PatientName = string.Empty;
            BloodPressure = string.Empty;
            Pulse = string.Empty;
            Temperature = string.Empty;
            ChiefComplaints = string.Empty;
            Diagnosis = string.Empty;

            RxMedicines.Clear();
            AddMedicineLine();

            RxTests.Clear();
            AddTestLine();

            IsEditing = false;
        }

        public void AddMedicineLine()
        {
            RxMedicines.Add(new PrescriptionMedicineLine());
        }

        public void RemoveMedicineLine(PrescriptionMedicineLine medicineLine)
        {
            if (RxMedicines.Count == 1)
            {
                medicineLine.MedicineName = string.Empty;
                medicineLine.Comments = string.Empty;
                return;
            }

            RxMedicines.Remove(medicineLine);
        }

        public void AddTestLine()
        {
            RxTests.Add(new PrescriptionTestLine());
        }

        public void RemoveTestLine(PrescriptionTestLine testLine)
        {
            if (RxTests.Count == 1)
            {
                testLine.TestName = string.Empty;
                testLine.Comments = string.Empty;
                return;
            }

            RxTests.Remove(testLine);
        }

        public void LoadPrescriptions()
        {
            Prescriptions.Clear();
            var serialNumber = 1;

            foreach (var prescription in _repository.GetPrescriptions(_selectedPatientFilterId))
            {
                prescription.SerialNumber = serialNumber++;
                Prescriptions.Add(prescription);
            }
        }

        public void UpdatePatientSuggestions(string query)
        {
            ReplaceCollection(PatientSuggestions, _repository.GetPatients(query));
        }

        public void UpdateFilterPatientSuggestions(string query)
        {
            ReplaceCollection(FilterPatientSuggestions, _repository.GetPatients(query));
        }

        public void UpdateMedicineSuggestions(string query)
        {
            ReplaceCollection(MedicineSuggestions, _repository.GetMedicines(query));
        }

        public void UpdateTestSuggestions(string query)
        {
            ReplaceCollection(TestSuggestions, _repository.GetTests(query));
        }

        partial void OnPatientFilterTextChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _selectedPatientFilterId = null;
            }
            else if (!FilterPatientSuggestions.Any(x => x.Id == _selectedPatientFilterId && x.Display == value))
            {
                _selectedPatientFilterId = null;
            }

            UpdateFilterPatientSuggestions(value);
            LoadPrescriptions();
        }

        partial void OnIsEditingChanged(bool value)
        {
            OnPropertyChanged(nameof(PrimaryButtonText));
        }

        public void SelectPatient(PatientLookup patient)
        {
            _selectedPatientId = patient.Id;
            PatientName = patient.Display;
        }

        public void SelectPatientFilter(PatientLookup patient)
        {
            _selectedPatientFilterId = patient.Id;
            PatientFilterText = patient.Display;
            LoadPrescriptions();
        }

        public void ApplyPatientFilter(long patientId)
        {
            var patient = _repository.GetPatientById(patientId);
            if (patient is null)
            {
                return;
            }

            _selectedPatientFilterId = patient.Id;
            PatientFilterText = patient.Display;
            LoadPrescriptions();
        }

        private PrescriptionDetails BuildPrescriptionDetails()
        {
            return new PrescriptionDetails
            {
                Header = new Prescription
                {
                    PatientId = _selectedPatientId ?? 0,
                    PatientName = GetSelectedPatientName(),
                    BloodPressure = BloodPressure,
                    Pulse = Pulse,
                    Temperature = Temperature,
                    ChiefComplaints = ChiefComplaints,
                    Diagnosis = Diagnosis
                },
                Medicines = GetNonEmptyMedicines(),
                Tests = GetNonEmptyTests()
            };
        }

        private List<PrescriptionMedicineLine> GetNonEmptyMedicines()
        {
            return
            [
                .. RxMedicines
                    .Where(x => !string.IsNullOrWhiteSpace(x.MedicineName))
                    .Select(x => new PrescriptionMedicineLine
                    {
                        MedicineId = x.MedicineId,
                        MedicineName = x.MedicineName,
                        Comments = x.Comments
                    })
            ];
        }

        private List<PrescriptionTestLine> GetNonEmptyTests()
        {
            return
            [
                .. RxTests
                    .Where(x => !string.IsNullOrWhiteSpace(x.TestName))
                    .Select(x => new PrescriptionTestLine
                    {
                        TestId = x.TestId,
                        TestName = x.TestName,
                        Comments = x.Comments
                    })
            ];
        }

        private string GetSelectedPatientName()
        {
            var selected = PatientSuggestions.FirstOrDefault(x => x.Id == _selectedPatientId);
            if (selected is not null)
            {
                return selected.Name;
            }

            var all = _repository.GetPatients(PatientName);
            var match = all.FirstOrDefault(x => x.Id == _selectedPatientId);
            return match?.Name ?? PatientName;
        }

        private bool TryResolveSelectedPatientId()
        {
            if (_selectedPatientId.HasValue)
            {
                return true;
            }

            var all = _repository.GetPatients(PatientName);
            var exact = all.FirstOrDefault(x =>
                string.Equals(x.Display, PatientName, StringComparison.OrdinalIgnoreCase));

            if (exact is null)
            {
                return false;
            }

            _selectedPatientId = exact.Id;
            PatientName = exact.Display;
            return true;
        }

        private static void ReplaceCollection(
            ObservableCollection<PatientLookup> target,
            IEnumerable<PatientLookup> source)
        {
            target.Clear();
            foreach (var item in source)
            {
                target.Add(item);
            }
        }

        private static void ReplaceCollection(
            ObservableCollection<Medicine> target,
            IEnumerable<Medicine> source)
        {
            target.Clear();
            foreach (var item in source)
            {
                target.Add(item);
            }
        }

        private static void ReplaceCollection(
            ObservableCollection<MedicalTest> target,
            IEnumerable<MedicalTest> source)
        {
            target.Clear();
            foreach (var item in source)
            {
                target.Add(item);
            }
        }
    }
}
