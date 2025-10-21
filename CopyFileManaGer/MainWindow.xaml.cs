using System.Windows.Forms;
using PropertyChanged;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using MessageBox = System.Windows.MessageBox;
using Application = System.Windows.Application;



namespace CopyFileManaGer;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    ViewModel model = new ViewModel();
    public MainWindow()
    {
        InitializeComponent();
        this.DataContext = model;
    }
    private void SourceBtn(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Multiselect = true;
        if (dialog.ShowDialog() == true)
        {
            model.SourceFiles.Clear();
            foreach (var file in dialog.FileNames)
            {
                model.SourceFiles.Add(file);
            }
            model.Source = string.Join(", ", dialog.SafeFileNames);
        }
    }
    private void DestBtn(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            CheckFileExists = false,
            FileName = "Виберіть папку і натисніть 'Відкрити'",
            Title = "Вибір папки для копіювання"
        };

        if (dialog.ShowDialog() == true)
        {
            string folderPath = Path.GetDirectoryName(dialog.FileName)!;
            model.Destination = DestTb.Text = folderPath;
        }
    }
    private async void CopyBtn(object sender, RoutedEventArgs e)
    {
        if (model.SourceFiles.Count == 0 || string.IsNullOrEmpty(model.Destination))
        {
            System.Windows.MessageBox.Show("Please select files and destination folder!");
            return;
        }

        model.Processes.Clear();

        foreach (string src in model.SourceFiles)
        {
            string filename = System.IO.Path.GetFileName(src);
            string destFile = System.IO.Path.Combine(model.Destination, filename);

            var info = new CopyProcessecInfo { Filename = filename, Percentage = 0 };
            model.AddProcess(info);
            await CopyFileAsync(src, destFile, info);
        }

        MessageBox.Show("All files copied successfully!");
    }
    private Task CopyFileAsync(string src, string dest, CopyProcessecInfo info)
    {
        return Task.Run(() =>
        {
            using FileStream srcStream = new FileStream(src, FileMode.Open, FileAccess.Read);
            using FileStream desStream = new FileStream(dest, FileMode.Create, FileAccess.Write);
            byte[] buffer = new byte[8192];
            int bytes;
            while ((bytes = srcStream.Read(buffer, 0, buffer.Length)) > 0)
            {
                desStream.Write(buffer, 0, bytes);
                float percent = desStream.Length / (srcStream.Length / 100f);
                info.Percentage = percent;
            }
        });
    }
}
[AddINotifyPropertyChangedInterface]
class ViewModel
{
    public ObservableCollection<CopyProcessecInfo> Processes { get; set; } = new();
    public ObservableCollection<string> SourceFiles { get; set; } = new();
    public string Source { get; set; }
    public string Destination { get; set; }
    public float Progress { get; set; }

    public void AddProcess(CopyProcessecInfo info)
    {
        Application.Current.Dispatcher.Invoke(() => Processes.Add(info));
    }
}
[AddINotifyPropertyChangedInterface]
class CopyProcessecInfo
{
    public string Filename { get; set; }
    public float Percentage { get; set; }
}