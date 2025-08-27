using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using ProductManager.ViewModels;

namespace ProductManager
{
    public class ViewLocator : IDataTemplate
    {
        public Control Build(object? data)
        {
            if (data == null)
                return new TextBlock { Text = "No data" };
            var name = data.GetType().FullName!.Replace("ViewModel", "View");

            var type = Type.GetType(name);
            if (type != null)
            {
                return (Control)Activator.CreateInstance(type)!;
            }

            return new TextBlock
            {
                Text = "View not found: " + name
            };
        }

        public bool Match(object? data)
        {
            return data is BaseViewModel;
        }
    }
}