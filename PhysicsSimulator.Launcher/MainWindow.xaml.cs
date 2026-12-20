using System.IO;
using System.Windows;
using Microsoft.Win32;
using System.Text.Json;
using System.Windows.Media;

using PhysicsSimulator.Configuration;
using PhysicsSimulator.Configuration.Models;
using PhysicsSimulator.Configuration.Exceptions;
using System.Diagnostics;

namespace PhysicsSimulator.Launcher
{
    public partial class MainWindow : Window
    {
        private string? _configurationPath;
        private SimulationConfiguration? _configuration;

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
            _configuration = null;
            _configurationPath = null;

            LaunchButton.IsEnabled = false;

            FilePathTextBox.Text = filePath;

            try
            {
                string json = File.ReadAllText(filePath);

                SimulationConfiguration configuration =
                    SimulationLoader.Parse(json);

                using JsonDocument document =
                    JsonDocument.Parse(json);

                JsonPreviewTextBox.Text =
                    JsonSerializer.Serialize(
                        document.RootElement,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }
                    );

                _configuration = configuration;
                _configurationPath = filePath;

                SetStatus(
                    $"{configuration.Name} — " +
                    $"{configuration.Bodies.Count} bodies loaded.",
                    "#22C55E"
                );

                LaunchButton.IsEnabled = true;
            }
            catch (ConfigurationValidationException exception)
            {
                ShowConfigurationError(
                    "Configuration validation failed:\n\n" +
                    string.Join("\n", exception.Errors)
                );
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
            _configuration = null;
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
            if (_configurationPath is null ||
                _configuration is null)
                return;

            string executablePath = Path.Combine(
                AppContext.BaseDirectory,
                "Simulator",
                "PhysicsSimulator.App.exe"
            );

            if (!File.Exists(executablePath))
            {
                MessageBox.Show(
                    this,
                    $"Simulator executable not found:\n{executablePath}",
                    "Launch error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return;
            }

            try
            {
                ProcessStartInfo startInfo = new()
                {
                    FileName = executablePath,
                    WorkingDirectory = Path.GetDirectoryName(executablePath)!,
                    UseShellExecute = false
                };

                startInfo.ArgumentList.Add(_configurationPath);

                using Process process =
                    Process.Start(startInfo)
                    ?? throw new InvalidOperationException(
                        "Unable to start simulation."
                    );

                SetStatus(
                    "Simulation process started.",
                    "#22C55E"
                );
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Launch error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
    }
}
