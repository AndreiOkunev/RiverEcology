using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace RiverEcology
{
    public partial class SettingsWindow : Window
    {
        public int WidthValue { get; set; } = 700;

        public IBrush ColorValue { get; set; } = Brushes.White;

        public bool IsApplied { get; private set; }

        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void Apply_Click(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse(WidthBox.Text, out int width)
                || width <= 0)
            {
                ErrorText.Text = "Введите корректную ширину";
                return;
            }

            WidthValue = width;

            if (WhiteRadio.IsChecked == true)
                ColorValue = Brushes.White;

            if (GreenRadio.IsChecked == true)
                ColorValue = Brushes.Honeydew;

            if (GrayRadio.IsChecked == true)
                ColorValue = Brushes.LightGray;

            IsApplied = true;

            Close();
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}