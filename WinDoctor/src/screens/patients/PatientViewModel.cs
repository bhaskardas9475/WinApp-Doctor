using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.patients
{
    public partial class PatientViewModel : ObservableObject
    {
        private readonly PatientRepository _patientRepository = new();
        private long? _editingPatientId;

        public ObservableCollection<Patient> Patients { get; } = new();

        [ObservableProperty]
        private string _patientName = string.Empty;

        [ObservableProperty]
        private string _mobile = string.Empty;

        [ObservableProperty]
        private string _gender = "Male";

        [ObservableProperty]
        private DateTimeOffset _dateOfBirth = DateTimeOffset.Now.AddYears(-30);

        [ObservableProperty]
        private double _weightKg;

        [ObservableProperty]
        private string _knownAllergies = string.Empty;

        [ObservableProperty]
        private string _comments = string.Empty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private bool _isEditing;

        public string PrimaryButtonText => IsEditing ? "Update Patient" : "Create Patient";

        public bool IsMale
        {
            get => Gender == "Male";
            set
            {
                if (value)
                {
                    Gender = "Male";
                }
            }
        }

        public bool IsFemale
        {
            get => Gender == "Female";
            set
            {
                if (value)
                {
                    Gender = "Female";
                }
            }
        }

        public bool IsOther
        {
            get => Gender == "Other";
            set
            {
                if (value)
                {
                    Gender = "Other";
                }
            }
        }

        public PatientViewModel()
        {
            LoadPatients();
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(PatientName))
            {
                return "Patient name is required.";
            }

            if (string.IsNullOrWhiteSpace(Mobile))
            {
                return "Mobile number is required.";
            }

            if (WeightKg <= 0)
            {
                return "Weight in KG should be greater than 0.";
            }

            if (_patientRepository.ExistsByNameAndMobile(PatientName, Mobile, _editingPatientId))
            {
                return "User already exists.";
            }

            return null;
        }

        public void SavePatient()
        {
            var patient = new Patient
            {
                Id = _editingPatientId ?? 0,
                Name = PatientName,
                Mobile = Mobile,
                Gender = Gender,
                Dob = DateOfBirth,
                WeightKg = WeightKg,
                KnownAllergies = KnownAllergies,
                Comments = Comments
            };

            if (IsEditing && _editingPatientId.HasValue)
            {
                _patientRepository.UpdatePatient(patient);
            }
            else
            {
                _patientRepository.AddPatient(patient);
            }

            CancelEdit();
            LoadPatients();
        }

        public void EditPatient(Patient patient)
        {
            _editingPatientId = patient.Id;
            PatientName = patient.Name;
            Mobile = patient.Mobile;
            Gender = patient.Gender;
            DateOfBirth = patient.Dob;
            WeightKg = patient.WeightKg;
            KnownAllergies = patient.KnownAllergies;
            Comments = patient.Comments;
            IsEditing = true;
        }

        public void DeletePatient(long id)
        {
            _patientRepository.DeletePatient(id);
            LoadPatients();

            if (_editingPatientId == id)
            {
                CancelEdit();
            }
        }

        public void CancelEdit()
        {
            _editingPatientId = null;
            PatientName = string.Empty;
            Mobile = string.Empty;
            Gender = "Male";
            DateOfBirth = DateTimeOffset.Now.AddYears(-30);
            WeightKg = 0;
            KnownAllergies = string.Empty;
            Comments = string.Empty;
            IsEditing = false;
        }

        public void LoadPatients()
        {
            Patients.Clear();
            var serialNumber = 1;

            foreach (var patient in _patientRepository.GetPatients(SearchText))
            {
                patient.SerialNumber = serialNumber++;
                Patients.Add(patient);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            LoadPatients();
        }

        partial void OnGenderChanged(string value)
        {
            OnPropertyChanged(nameof(IsMale));
            OnPropertyChanged(nameof(IsFemale));
            OnPropertyChanged(nameof(IsOther));
        }

        partial void OnIsEditingChanged(bool value)
        {
            OnPropertyChanged(nameof(PrimaryButtonText));
        }
    }
}
