using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ShipApp
{
    public partial class Settings_Window : Window
    {
        public bool IsApplied {get; private set;} = false;
        public double SelectedWidth {get; private set;}
        public string SelectedColor{get; private set;}

        public Settings_Window()
        {
            InitializeComponent();
        }

        public Settings_Window(double width, string color)
        {
            InitializeComponent();
            var width_window = width.ToString();
            this.width_window.Text = width_window;
            SelectedColor = color;
        }

        private void Save_Button(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            double.TryParse(this.width_window.Text, out double width);
            if (width > 1000 || width < 600) 
            {
                ErrorText.Text = "Ошибка: введите ширину от 600 до 1000";
                return;

            }

            if (rbLightBlue.IsChecked == true)
            {
                SelectedColor = "#E2F4EE";
            }

            if (rbMintBlue.IsChecked == true)
            {
                SelectedColor = "#D2EFE2";
            }

            if (rbFog.IsChecked == true)
            {
                SelectedColor = "#DCE1E5";
            }

            SelectedWidth = width;
            IsApplied = true;
            Close();
        }

        private void Cancel_Button(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            IsApplied = false;
            Close();
        }
    }
}