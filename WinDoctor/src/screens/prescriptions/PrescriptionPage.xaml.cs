using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Threading.Tasks;
using WinDoctor.src.models;
using Windows.Foundation;

namespace WinDoctor.src.screens.prescriptions
{
    public sealed partial class PrescriptionPage : Page
    {
        public PrescriptionViewModel ViewModel { get; } = new PrescriptionViewModel();

        public PrescriptionPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is long patientId && patientId > 0)
            {
                ViewModel.ApplyPatientFilter(patientId);
            }
        }

        private async void SavePrescription_Click(object sender, RoutedEventArgs e)
        {
            var validationMessage = ViewModel.Validate();
            if (validationMessage is not null)
            {
                await ShowMessageAsync("Validation", validationMessage);
                return;
            }

            ViewModel.SavePrescription();
        }

        private void ClearPrescription_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.CancelEdit();
        }

        private void AddMedicineLine_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.AddMedicineLine();
        }

        private void RemoveMedicineLine_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is PrescriptionMedicineLine line)
            {
                ViewModel.RemoveMedicineLine(line);
            }
        }

        private void AddTestLine_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.AddTestLine();
        }

        private void RemoveTestLine_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is PrescriptionTestLine line)
            {
                ViewModel.RemoveTestLine(line);
            }
        }

        private void EditPrescription_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Prescription prescription)
            {
                ViewModel.EditPrescription(prescription.Id);
            }
        }

        private void ClonePrescription_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Prescription prescription)
            {
                ViewModel.ClonePrescription(prescription.Id);
            }
        }

        private void PrintPrescription_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Prescription prescription)
            {
                Frame.Navigate(typeof(PrescriptionPrintPage), prescription.Id);
            }
        }

        private async void DeletePrescription_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is not Prescription prescription)
            {
                return;
            }

            var dialog = new ContentDialog
            {
                Title = "Delete prescription",
                Content = $"Delete prescription for {prescription.PatientName}?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = XamlRoot
            };

            var result = await ShowDialogAsync(dialog);
            if (result == ContentDialogResult.Primary)
            {
                ViewModel.DeletePrescription(prescription.Id);
            }
        }

        private void PatientNameBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                ViewModel.UpdatePatientSuggestions(sender.Text);
            }
        }

        private void PatientNameBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            if (args.SelectedItem is PatientLookup patient)
            {
                ViewModel.SelectPatient(patient);
            }
        }

        private void FilterPatientBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                ViewModel.PatientFilterText = sender.Text;
                ViewModel.UpdateFilterPatientSuggestions(sender.Text);
            }
        }

        private void FilterPatientBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            if (args.SelectedItem is PatientLookup patient)
            {
                ViewModel.SelectPatientFilter(patient);
            }
        }

        private void MedicineLineBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                if (sender.DataContext is PrescriptionMedicineLine line)
                {
                    line.MedicineId = null;
                }

                ViewModel.UpdateMedicineSuggestions(sender.Text);
            }
        }

        private void MedicineLineBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            if (args.SelectedItem is Medicine medicine &&
                sender.DataContext is PrescriptionMedicineLine line)
            {
                line.MedicineId = medicine.Id;
                line.MedicineName = medicine.DrugName;
            }
        }

        private void TestLineBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                if (sender.DataContext is PrescriptionTestLine line)
                {
                    line.TestId = null;
                }

                ViewModel.UpdateTestSuggestions(sender.Text);
            }
        }

        private void TestLineBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            if (args.SelectedItem is MedicalTest medicalTest &&
                sender.DataContext is PrescriptionTestLine line)
            {
                line.TestId = medicalTest.Id;
                line.TestName = medicalTest.TestName;
            }
        }

        private async Task ShowMessageAsync(string title, string message)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = XamlRoot
            };

            await ShowDialogAsync(dialog);
        }

        private static Task<ContentDialogResult> ShowDialogAsync(ContentDialog dialog)
        {
            var completionSource = new TaskCompletionSource<ContentDialogResult>();
            var operation = dialog.ShowAsync();

            operation.Completed = (info, status) =>
            {
                switch (status)
                {
                    case AsyncStatus.Completed:
                        completionSource.TrySetResult(info.GetResults());
                        break;
                    case AsyncStatus.Canceled:
                        completionSource.TrySetCanceled();
                        break;
                    case AsyncStatus.Error:
                        completionSource.TrySetException(info.ErrorCode);
                        break;
                }
            };

            return completionSource.Task;
        }
    }
}
