using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ProductManager.ViewModels;

namespace ProductManager.Services
{
    public class NavigationService
    {
        private readonly Window _mainWindow;
        public event Action<BaseViewModel>? OnViewModelChanged;

        public NavigationService(Window mainWindow) => _mainWindow = mainWindow;

        public void NavigateTo(BaseViewModel viewModel) => OnViewModelChanged?.Invoke(viewModel);

        public async Task<bool> ShowConfirmationAsync(string title, string message)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 300,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var yes = new Button { Content = "Yes", Width = 80 };
            var no  = new Button { Content = "No",  Width = 80 };
            yes.Click += (_, __) => dialog.Close(true);
            no.Click  += (_, __) => dialog.Close(false);

            dialog.Content = new StackPanel
            {
                Margin = new Thickness(15),
                Spacing = 10,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                    new StackPanel
                    {
                        Orientation = Avalonia.Layout.Orientation.Horizontal,
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
                        Spacing = 10,
                        Children = { yes, no }
                    }
                }
            };

            return await dialog.ShowDialog<bool>(_mainWindow);
        }
    }
}