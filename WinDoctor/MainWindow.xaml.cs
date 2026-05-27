using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System.Collections.Generic;
using WinDoctor.src.screens.dashboard;
using WinDoctor.src.screens.medicines;
using WinDoctor.src.screens.patients;
using WinDoctor.src.screens.prescriptions;
using WinDoctor.src.screens.tests;
using Microsoft.UI.Windowing;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinDoctor
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private readonly Dictionary<string, System.Type> _routes = new()
        {
            ["dashboard"] = typeof(DashboardPage),
            ["patients"] = typeof(PatientPage),
            ["prescriptions"] = typeof(PrescriptionPage),
            ["tests"] = typeof(TestsPage),
            ["medicines"] = typeof(MedicinesPage)
        };

        public MainWindow()
        {
            InitializeComponent();
            AppWindow.TitleBar.ExtendsContentIntoTitleBar = true;
           
            RootFrame.Navigated += RootFrame_Navigated;
            NavigateTo("dashboard");
        }

        private void AppNavigationView_SelectionChanged(
            NavigationView sender,
            NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer?.Tag is string routeKey)
            {
                NavigateTo(routeKey);
            }
        }

        private void RootFrame_Navigated(object sender, NavigationEventArgs e)
        {
            foreach (NavigationViewItemBase item in AppNavigationView.MenuItems)
            {
                if (item is NavigationViewItem navigationItem &&
                    navigationItem.Tag is string routeKey &&
                    _routes[routeKey] == e.SourcePageType)
                {
                    AppNavigationView.SelectedItem = navigationItem;
                    break;
                }
            }
        }

        private void NavigateTo(string routeKey)
        {
            if (_routes.TryGetValue(routeKey, out var pageType) &&
                RootFrame.CurrentSourcePageType != pageType)
            {
                RootFrame.Navigate(pageType);
            }
        }
    }
}
