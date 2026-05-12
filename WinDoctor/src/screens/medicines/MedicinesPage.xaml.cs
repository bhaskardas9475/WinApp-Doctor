using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using WinDoctor.src.models;
using Windows.Foundation;

namespace WinDoctor.src.screens.medicines
{
    public sealed partial class MedicinesPage : Page
    {
        public MedicineViewModel ViewModel { get; } = new MedicineViewModel();

        public MedicinesPage()
        {
            InitializeComponent();
        }

        private async void SaveMedicine_Click(object sender, RoutedEventArgs e)
        {
            var validationMessage = ViewModel.Validate();
            if (validationMessage is not null)
            {
                await ShowMessageAsync("Validation", validationMessage);
                return;
            }

            ViewModel.SaveMedicine();
        }

        private void ClearMedicine_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.CancelEdit();
        }

        private void EditMedicine_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is Medicine medicine)
            {
                ViewModel.EditMedicine(medicine);
            }
        }

        private async void DeleteMedicine_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is not Medicine medicine)
            {
                return;
            }

            var dialog = new ContentDialog
            {
                Title = "Delete medicine",
                Content = $"Delete {medicine.DrugName} from the medicine list?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = XamlRoot
            };

            var result = await ShowDialogAsync(dialog);
            if (result == ContentDialogResult.Primary)
            {
                ViewModel.DeleteMedicine(medicine.Id);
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
