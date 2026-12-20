
using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace PhysicsSimulator.Launcher
{
    public partial class MainWindow : Window
    {
        private string? _configurationPath;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BrowseButton_Click(
            object sender,
            RoutedEventArgs e
        )
        {
            OpenFileDialog dialog = new()
            {
                Title = "Select simulation configuration",
                Filter = "JSON files (*.json)|*.json",
                DefaultExt = ".json",
                Multiselect = false,
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) != true)
                return;

            LoadConfiguration(dialog.FileName);
        }

        private void LoadConfiguration(string filePath)
        {
            _configurationPath = null;
            LaunchButton.IsEnabled = false;

            FilePathTextBox.Text = filePath;

            try
            {
                string json = File.ReadAllText(filePath);

                using JsonDocument document =
                    JsonDocument.Parse(json);

                if (document.RootElement.ValueKind
                    != JsonValueKind.Object)
                {
                    throw new JsonException(
                        "The configuration must be a JSON object."
                    );
                }

                string formattedJson =
                    JsonSerializer.Serialize(
                        document.RootElement,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }
                    );

                JsonPreviewTextBox.Text = formattedJson;

                _configurationPath = filePath;

                SetStatus(
                    "JSON configuration loaded successfully.",
                    "#22C55E"
                );

                LaunchButton.IsEnabled = true;
            }
            catch (JsonException exception)
            {
                ShowConfigurationError(
                    $"Invalid JSON: {exception.Message}"
                );
            }
            catch (IOException exception)
            {
                ShowConfigurationError(exception.Message);
            }
            catch (UnauthorizedAccessException exception)
            {
                ShowConfigurationError(exception.Message);
            }
        }

        private void ShowConfigurationError(string message)
        {
            _configurationPath = null;

            LaunchButton.IsEnabled = false;

            JsonPreviewTextBox.Text = message;

            SetStatus(
                "Failed to load configuration.",
                "#EF4444"
            );
        }

        private void SetStatus(
            string message,
            string color
        )
        {
            StatusTextBlock.Text = message;

            StatusTextBlock.Foreground =
                new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString(color)
                );
        }

        private void LaunchButton_Click(
            object sender,
            RoutedEventArgs e
        )
        {
            if (_configurationPath is null)
                return;

            MessageBox.Show(
                this,
                $"Selected configuration:\n{_configurationPath}",
                "Simulation Launcher",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
    }
}
