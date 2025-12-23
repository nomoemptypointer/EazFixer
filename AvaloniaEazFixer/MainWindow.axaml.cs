using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AvaloniaEazFixer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void RunClicked(object? sender, RoutedEventArgs e)
        {
            var input = InputFileTextBox.Text;
            var output = OutputFileTextBox.Text;
            var keepTypes = KeepTypesCheckBox.IsChecked == true;
            var virtFix = VirtFixCheckBox.IsChecked == true;

            if (string.IsNullOrWhiteSpace(input))
            {
                AppendLog("Input file not selected.");
                return;
            }

            AppendLog("Running EazFixer...");
            await Task.Run(() =>
            {
                try
                {
                    EazFixer.EazFixerRunner.Run(input, output, keepTypes, virtFix, AppendLog);
                }
                catch (Exception ex)
                {
                    AppendLog("ERROR: " + ex.Message);
                }
            });

            AppendLog("Done.");
        }

        private void AppendLog(string message)
        {
            Dispatcher.UIThread.Post(() =>
            {
                LogTextBox.Text += message + Environment.NewLine;
                LogTextBox.CaretIndex = LogTextBox.Text.Length;
            });
        }

        private async void BrowseInput(object? sender, RoutedEventArgs e)
        {
#pragma warning disable CS0618
            var dlg = new OpenFileDialog
            {
                Title = "Select Input File",
                AllowMultiple = false,
                Filters = { new FileDialogFilter { Name = "Assembly", Extensions = { "exe", "dll" } } }
            };

            var result = await dlg.ShowAsync(this);
            if (result?.Length > 0)
                InputFileTextBox.Text = result[0];
        }

        private async void BrowseOutput(object? sender, RoutedEventArgs e)
        {
#pragma warning disable CS0618
            var dlg = new SaveFileDialog
            {
                Title = "Select Output File",
                Filters = { new FileDialogFilter { Name = "Assembly", Extensions = { "exe", "dll" } } }
            };

            var result = await dlg.ShowAsync(this);
            if (!string.IsNullOrEmpty(result))
                OutputFileTextBox.Text = result;
        }
    }
}
