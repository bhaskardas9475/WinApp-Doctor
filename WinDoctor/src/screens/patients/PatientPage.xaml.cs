using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using WinDoctor.src.models;
using WinDoctor.src.screens.prescriptions;
using Windows.Foundation;

namespace WinDoctor.src.screens.patients
{
    public sealed partial class PatientPage : Page
    {
        public PatientViewModel ViewModel { get; } = new PatientViewModel();

        public PatientPage()
        {
            InitializeComponent();
        }

        private async void SavePatient_Click(object sender, RoutedEventArgs e)
        {
            var validationMessage = ViewModel.Validate();
            if (validationMessage is not null)
            {
                await ShowMessageAsync("Validation", validationMessage);
                return;
            }

            ViewModel.SavePatient();
        }

        private void ClearPatient_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.CancelEdit();
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Patient patient)
            {
                ViewModel.EditPatient(patient);
            }
        }

        private async void DeletePatient_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is not Patient patient)
            {
                return;
            }

            var dialog = new ContentDialog
            {
                Title = "Delete patient",
                Content = $"Delete {patient.Name} from the patient list?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = XamlRoot
            };

            var result = await ShowDialogAsync(dialog);
            if (result == ContentDialogResult.Primary)
            {
                ViewModel.DeletePatient(patient.Id);
            }
        }

        private void OpenPrescriptions_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Patient patient)
            {
                Frame.Navigate(typeof(PrescriptionPage), patient.Id);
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
