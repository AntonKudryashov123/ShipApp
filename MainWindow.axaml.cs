using Avalonia.Controls;
using Avalonia.Media;
using System;
namespace ShipApp
{
    public partial class MainWindow : Window
    {
        public bool IsTonnageSelected { get; set; } = true;
        public bool IsClassSelected { get; set; }
        public bool IsCrewSelected { get; set; }
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate(int operation)
        {
            if (string.IsNullOrWhiteSpace(ShipName.Text))
            {
                ResultText.Text = "Ошибка: введите название судна";
                return;
            }
            if (double.TryParse(Tonnage.Text, out double Tonnage_value) == false)
            {
                ResultText.Text = "Ошибка: тоннаж должен быть числом";
                return;
            }

            if (Tonnage_value <= 0)
            {
                ResultText.Text = "Ошибка: введите корректный тоннаж";
                return;
            }

            if (int.TryParse(CrewCount.Text, out int Crew_value) == false)
            {
                ResultText.Text = "Ошибка: введите корректное количество(число) членов экипажа";
                return;
            }
            if (Crew_value <= 0)
            {
                ResultText.Text = "Ошибка: количество членов экипажа не может быть меньше или равным нулю";
                return;
            }

            string shipClass = "";
            int normCrew = 0;

            if (Tonnage_value < 1000)
            {
                shipClass = "Малое судно";
                normCrew = 5;
            }
            else if (Tonnage_value < 10000)
            {
                shipClass = "Среднее судно";
                normCrew = 20;
            }

            else if (Tonnage_value < 50000)
            {
                shipClass = "Крупное судно";
                normCrew = 40;
            }
            else
            {
                shipClass = "Океанское судно";
                normCrew = 60;
            }
            string result = "";

            switch (operation)
            {
                case 1:

                    var expectation = Math.Round(Tonnage_value / Crew_value, 2);
                    result = $"Судно \"{ShipName.Text}\": тоннаж на 1 члена экипажа = {expectation} т/чел.";

                    break;

                case 2:

                    result = $"Судно \"{ShipName.Text}\": класс — {shipClass}.";
                    break;

                case 3:
                    if (Crew_value == normCrew) result = "Укомплектовано строго по норме";

                    if (Crew_value > normCrew) result = "Переукомплектовано";

                    if (Crew_value < normCrew) result = "Недоукомплектовано";

                    break;


            }
            if (ShowNormCheckBox.IsChecked == true)
            {
                result += $"\n\nНорма экипажа для класса {shipClass}: {normCrew} чел.";
            }
            ResultText.Text = result;
        }

        private void Calculate_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Calculate(1);
        }

        private void Calculate_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Calculate(2);
        }

        private void Calculate_3(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Calculate(3);
        }
        private void Clear_Fields(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ShipName.Text = "";
            Tonnage.Text = "";
            CrewCount.Text = "";
            ResultText.Text = "-";
        }

        private void Exit_App(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Close();
        }

        private void Toggle_ToolBar(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            //ToolBarPanel.IsVisible = ShowToolBarMenuItem.IsChecked;
        }

        private async void Settings_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var settings = new Settings_Window(this.Width, this.Background.ToString());
            await settings.ShowDialog(this);
            if (settings.IsApplied == true)
            {
                this.Width = settings.SelectedWidth;
                this.Background = Brush.Parse(settings.SelectedColor);
            }
        }
    }
}