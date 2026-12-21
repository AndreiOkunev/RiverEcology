using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using System;

namespace RiverEcology
{
    public partial class MainWindow : Window
    {
        private int operation = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Density_Click(object? sender, PointerPressedEventArgs e)
        {
            operation = 0;
            Calculate();
        }

        private void Pollution_Click(object? sender, PointerPressedEventArgs e)
        {
            operation = 1;
            Calculate();
        }

        private void Category_Click(object? sender, PointerPressedEventArgs e)
        {
            operation = 2;
            Calculate();
        }

        private void Calculate()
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

            if (operation == 0)
            {
                ResultText.Text = "Предприятий на 100 км: "
                    + density.ToString("F2");
            }
            else if (operation == 1)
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