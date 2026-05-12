using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.medicines
{
    public partial class MedicineViewModel : ObservableObject
    {
        private readonly MedicineRepository _medicineRepository = new();
        private long? _editingMedicineId;

        private const string DefaultTiming = "After food";
        private const string DefaultForm = "Tablets";

        public ObservableCollection<Medicine> Medicines { get; } = new();

        public string[] TimingOptions { get; } =
        [
            "Before food",
            "After food",
            "With food"
        ];

        public string[] FormOptions { get; } =
        [
            "Sugar globules",
            "Tablets",
            "Liquid dilutions",
            "Ointments",
            "Gels",
            "Creams"
        ];

        [ObservableProperty]
        private string _drugName = string.Empty;

        [ObservableProperty]
        private string _strength = string.Empty;

        [ObservableProperty]
        private string _selectedTiming = DefaultTiming;

        [ObservableProperty]
        private string _selectedForm = DefaultForm;

        [ObservableProperty]
        private string _dosageInstruction = string.Empty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private bool _isEditing;

        public string PrimaryButtonText => IsEditing ? "Update Medicine" : "Create Medicine";

        public MedicineViewModel()
        {
            LoadMedicines();
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(DrugName))
            {
                return "Drug name is required.";
            }

            if (string.IsNullOrWhiteSpace(Strength))
            {
                return "Strength is required.";
            }

            if (string.IsNullOrWhiteSpace(SelectedTiming))
            {
                return "Timing is required.";
            }

            if (string.IsNullOrWhiteSpace(SelectedForm))
            {
                return "Form is required.";
            }

            return null;
        }

        public void SaveMedicine()
        {
            var medicine = new Medicine
            {
                Id = _editingMedicineId ?? 0,
                DrugName = DrugName,
                Strength = Strength,
                Timing = SelectedTiming,
                Form = SelectedForm,
                DosageInstruction = DosageInstruction
            };

            if (IsEditing && _editingMedicineId.HasValue)
            {
                _medicineRepository.UpdateMedicine(medicine);
            }
            else
            {
                _medicineRepository.AddMedicine(medicine);
            }

            CancelEdit();
            LoadMedicines();
        }

        public void EditMedicine(Medicine medicine)
        {
            _editingMedicineId = medicine.Id;
            DrugName = medicine.DrugName;
            Strength = medicine.Strength;
            SelectedTiming = medicine.Timing;
            SelectedForm = medicine.Form;
            DosageInstruction = medicine.DosageInstruction;
            IsEditing = true;
        }

        public void DeleteMedicine(long id)
        {
            _medicineRepository.DeleteMedicine(id);
            LoadMedicines();

            if (_editingMedicineId == id)
            {
                CancelEdit();
            }
        }

        public void CancelEdit()
        {
            _editingMedicineId = null;
            DrugName = string.Empty;
            Strength = string.Empty;
            SelectedTiming = DefaultTiming;
            SelectedForm = DefaultForm;
            DosageInstruction = string.Empty;
            IsEditing = false;
        }

        public void LoadMedicines()
        {
            Medicines.Clear();
            var serialNumber = 1;

            foreach (var medicine in _medicineRepository.GetMedicines(SearchText))
            {
                medicine.SerialNumber = serialNumber++;
                Medicines.Add(medicine);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            LoadMedicines();
        }

        partial void OnIsEditingChanged(bool value)
        {
            OnPropertyChanged(nameof(PrimaryButtonText));
        }
    }
}
