using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace ShipApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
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
                normCrew = 20; }
            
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
            if (RbTonnagePerCrew.IsChecked == true)
            {
                var expectation = Math.Round(Tonnage_value / Crew_value,2);
                result = $"Судно \"{ShipName.Text}\": тоннаж на 1 члена экипажа = {expectation} т/чел.";

            }

            if (RbCrewComplement.IsChecked == true)
            {
                if (Crew_value == normCrew) result = " Укомплектовано строго по норме";
                
                if (Crew_value > normCrew) result = "Переукомплектовано";
                
                if (Crew_value < normCrew) result = "Недоукомплектовано";
            }

            if (RbShipClass.IsChecked == true)
            {
                result = $"Судно \"{ShipName.Text}\": класс — {shipClass}.";
            }
            if (ShowNormCheckBox.IsChecked == true)
            {
                result += $"\nНорма экипажа для класса {shipClass}: {normCrew} чел.";
            }

            ResultText.Text = result;
        }
    }
}