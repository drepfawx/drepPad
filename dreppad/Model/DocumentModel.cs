using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace dreppad.Model
{
    public class DocumentModel : INotifyPropertyChanged
    {
        private string _text = "";
        private string? _filePath;
        private string _name = "Untitled";
        private bool _unsaved;
        private int _cursor;
        public event PropertyChangedEventHandler? PropertyChanged;

        public string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value;
                    Unsaved = true;
                    OnPropertyChanged();
                }
            }
        }

        public int Cursor
        {
            get => _cursor;
            set { _cursor = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string? FilePath
        {
            get => _filePath;
            set { _filePath = value; OnPropertyChanged(); }
        }

        public bool Unsaved
        {
            get => _unsaved;
            set
            {
                _unsaved = value;
                OnPropertyChanged();
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}