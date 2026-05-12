using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using WinDoctor.src.models;

namespace WinDoctor.src.screens.tests
{
    public partial class TestViewModel : ObservableObject
    {
        private readonly TestRepository _testRepository = new();
        private long? _editingTestId;

        private const string DefaultUrgency = "Normal";

        public ObservableCollection<MedicalTest> Tests { get; } = new();

        [ObservableProperty]
        private string _testName = string.Empty;

        [ObservableProperty]
        private string _instruction = string.Empty;

        [ObservableProperty]
        private string _urgency = DefaultUrgency;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private bool _isEditing;

        public string PrimaryButtonText => IsEditing ? "Update Test" : "Create Test";

        public bool IsNormal
        {
            get => Urgency == "Normal";
            set
            {
                if (value)
                {
                    Urgency = "Normal";
                }
            }
        }

        public bool IsUrgent
        {
            get => Urgency == "Urgent";
            set
            {
                if (value)
                {
                    Urgency = "Urgent";
                }
            }
        }

        public TestViewModel()
        {
            LoadTests();
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(TestName))
            {
                return "Test name is required.";
            }

            if (string.IsNullOrWhiteSpace(Urgency))
            {
                return "Urgency is required.";
            }

            return null;
        }

        public void SaveTest()
        {
            var medicalTest = new MedicalTest
            {
                Id = _editingTestId ?? 0,
                TestName = TestName,
                Instruction = Instruction,
                Urgency = Urgency
            };

            if (IsEditing && _editingTestId.HasValue)
            {
                _testRepository.UpdateTest(medicalTest);
            }
            else
            {
                _testRepository.AddTest(medicalTest);
            }

            CancelEdit();
            LoadTests();
        }

        public void EditTest(MedicalTest medicalTest)
        {
            _editingTestId = medicalTest.Id;
            TestName = medicalTest.TestName;
            Instruction = medicalTest.Instruction;
            Urgency = medicalTest.Urgency;
            IsEditing = true;
        }

        public void DeleteTest(long id)
        {
            _testRepository.DeleteTest(id);
            LoadTests();

            if (_editingTestId == id)
            {
                CancelEdit();
            }
        }

        public void CancelEdit()
        {
            _editingTestId = null;
            TestName = string.Empty;
            Instruction = string.Empty;
            Urgency = DefaultUrgency;
            IsEditing = false;
        }

        public void LoadTests()
        {
            Tests.Clear();
            var serialNumber = 1;

            foreach (var medicalTest in _testRepository.GetTests(SearchText))
            {
                medicalTest.SerialNumber = serialNumber++;
                Tests.Add(medicalTest);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            LoadTests();
        }

        partial void OnUrgencyChanged(string value)
        {
            OnPropertyChanged(nameof(IsNormal));
            OnPropertyChanged(nameof(IsUrgent));
        }

        partial void OnIsEditingChanged(bool value)
        {
            OnPropertyChanged(nameof(PrimaryButtonText));
        }
    }
}
