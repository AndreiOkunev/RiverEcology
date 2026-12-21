using Avalonia.Controls;
using System;
using System.ComponentModel;

namespace RiverEcology
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string riverNameValue = "";
        private string riverLengthValue = "";
        private string enterpriseCountValue = "";

        private int operation = 0;

        private bool useCoefficient = false;

        public bool UseCoefficient
        {
            get => useCoefficient;
            set
            {
                useCoefficient = value;

                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(UseCoefficient)));

                Calculate();
            }
        }

        public new event PropertyChangedEventHandler? PropertyChanged;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public string RiverNameValue
        {
            get => riverNameValue;
            set
            {
                riverNameValue = value;
                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(RiverNameValue)));

                Calculate();
            }
        }

        public string RiverLengthValue
        {
            get => riverLengthValue;
            set
            {
                riverLengthValue = value;
                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(RiverLengthValue)));

                Calculate();
            }
        }

        public string EnterpriseCountValue
        {
            get => enterpriseCountValue;
            set
            {
                enterpriseCountValue = value;
                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(EnterpriseCountValue)));

                Calculate();
            }
        }

        public string Result { get; set; } = "";

        public void ShowDensity()
        {
            operation = 0;
            Calculate();
        }

        public void ShowPollution()
        {
            operation = 1;
            Calculate();
        }

        public void ShowCategory()
        {
            operation = 2;
            Calculate();
        }

        public void Calculate()
        {
            if (string.IsNullOrWhiteSpace(RiverNameValue) ||
                !double.TryParse(RiverLengthValue, out double length) ||
                !double.IsFinite(length) ||
                length <= 0 ||
                !int.TryParse(EnterpriseCountValue, out int count) ||
                count < 0)
            {
                Result = "Введите корректные данные";

                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(Result)));

                return;
            }

            double density = count / length * 100;
            double coefficient = UseCoefficient ? 1.5 : 1.0;
            double pollution = Math.Min(density * coefficient, 100);

            if (operation == 0)
            {
                Result = RiverNameValue +
                    "\nПредприятий на 100 км русла: " +
                    density.ToString("F2");
            }
            else if (operation == 1)
            {
                Result = RiverNameValue +
                    "\nЗагрязнённость: " +
                    pollution.ToString("F2") + "%";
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

                Result = RiverNameValue +
                    "\nКатегория экологической нагрузки: " +
                    category;
            }

            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(Result)));
        }

        public async void Settings()
        {
            var settings = new SettingsWindow();

            await settings.ShowDialog(this);

            if (settings.IsApplied)
            {
                Width = settings.WidthValue;
                Background = settings.ColorValue;
            }
        }
    }
}