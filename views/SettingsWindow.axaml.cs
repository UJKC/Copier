using Avalonia.Controls;
using Avalonia.Interactivity;
using copier.Helper;
using System;

namespace copier.Views
{
    public partial class SettingsWindow : Window
    {
        private readonly string _configPath;
        private CopierConfig _config;

        public SettingsWindow(string configPath)
        {
            InitializeComponent();

            _configPath = configPath;

            // Load existing password
            _config = CopierConfigService.Load(_configPath);

            var passwordBox = this.FindControl<TextBox>("PasswordBox");
            passwordBox.Text = _config.Password; // Prefill

            var copierLimit = this.FindControl<TextBox>("CopierLimit");
            copierLimit.Text = _config.Limit.ToString(); // Prefill

            var errorText = this.FindControl<TextBlock>("ErrorText");
            errorText.Text = "";

            var saveButton = this.FindControl<Button>("SaveButton");
            saveButton.Click += OnSaveClicked;

            var backButton = this.FindControl<Button>("BackButton");
            backButton.Click += OnBackClicked;
        }

        private void OnSaveClicked(object? sender, RoutedEventArgs e)
        {
            var passwordBox = this.FindControl<TextBox>("PasswordBox");
            var errorText = this.FindControl<TextBlock>("ErrorText");
            var copierLimit = this.FindControl<TextBox>("CopierLimit");

            if (string.IsNullOrWhiteSpace(passwordBox.Text))
            {
                errorText.Text = "Password cannot be empty";
                AppFileLogger.AddText("Return after Password!");
                return;
            }

            if (string.IsNullOrWhiteSpace(copierLimit.Text))
            {
                errorText.Text = "Please fill the copier Limit";
                AppFileLogger.AddText("Limit return after Password!");
                return;
            }

            try
            {
                _config.Password = passwordBox.Text;
                _config.Limit = int.Parse(copierLimit.Text);
                AppFileLogger.AddText("Return before Save!");
                CopierConfigService.Save(_configPath, _config);
                AppFileLogger.AddText("Return after Save!");

                errorText.Text = "Password saved!";

                ReturnToMainWindow();
            }
            catch (Exception ex)
            {
                errorText.Text = "Error saving password: " + ex.Message;
            }
        }

        private void OnBackClicked(object? sender, RoutedEventArgs e)
        {
            ReturnToMainWindow();
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        private void ReturnToMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();

            Close();
        }
    }
}
