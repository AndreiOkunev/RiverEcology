using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace RiverEcology
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RiverName.Text) ||
                !double.TryParse(RiverLength.Text, out double length) ||
                !double.IsFinite(length) ||
                length <= 0 ||
                !int.TryParse(EnterpriseCount.Text, out int count) ||
                count < 0)
            {
                ResultText.Text = "Введите корректные данные";
                return;
            }

            double density = count / length * 100;
            double coefficient = CoefficientCheck.IsChecked == true ? 1.5 : 1.0;
            double pollution = Math.Min(density * coefficient, 100);

            if (DensityRadio.IsChecked == true)
            {
                ResultText.Text = "Предприятий на 100 км: "
                    + density.ToString("F2");
            }
            else if (PollutionRadio.IsChecked == true)
            {
                ResultText.Text = "Загрязнённость: "
                    + pollution.ToString("F2") + "%";
            }
            else
            {
                string category;

                if (pollution < 20)
                    category = "Низкая";
                else if (pollution < 50)
                    category = "Средняя";
                else
                    category = "Высокая";

                ResultText.Text = "Категория: " + category;
            }
        }
    }
}