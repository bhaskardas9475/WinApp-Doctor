using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using WinDoctor.src.models;
using Windows.Foundation;

namespace WinDoctor.src.screens.tests
{
    public sealed partial class TestsPage : Page
    {
        public TestViewModel ViewModel { get; } = new TestViewModel();

        public TestsPage()
        {
            InitializeComponent();
        }

        private async void SaveTest_Click(object sender, RoutedEventArgs e)
        {
            var validationMessage = ViewModel.Validate();
            if (validationMessage is not null)
            {
                await ShowMessageAsync("Validation", validationMessage);
                return;
            }

            ViewModel.SaveTest();
        }

        private void ClearTest_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.CancelEdit();
        }

        private void EditTest_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is MedicalTest medicalTest)
            {
                ViewModel.EditTest(medicalTest);
            }
        }

        private async void DeleteTest_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is not MedicalTest medicalTest)
            {
                return;
            }

            var dialog = new ContentDialog
            {
                Title = "Delete test",
                Content = $"Delete {medicalTest.TestName} from the tests list?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = XamlRoot
            };

            var result = await ShowDialogAsync(dialog);
            if (result == ContentDialogResult.Primary)
            {
                ViewModel.DeleteTest(medicalTest.Id);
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
