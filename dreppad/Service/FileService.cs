using Microsoft.Win32;
using System.IO;

namespace dreppad.Service
{
    public class FileService
    {
        public string? ShowSaveFileDialog(string defaultFileName)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = defaultFileName
            };

            if (dialog.ShowDialog() == true) return dialog.FileName;
            return null;
        }
        public string? ShowOpenFileDialog()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true) return dialog.FileName;
            return null;
        }

        public void SaveFile(string filePath, string content)
        {
            File.WriteAllText(filePath, content);
        }
        public string ReadFile(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }
}