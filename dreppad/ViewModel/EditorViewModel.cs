using dreppad.Helper;
using dreppad.Model;
using dreppad.State;
using dreppad.Service;
using dreppad.Command;
using System.IO;
using System.ComponentModel;
using CommandManager = dreppad.Command.CommandManager;
using WpfCommand = System.Windows.Input.ICommand;

namespace dreppad.ViewModel
{
    public class EditorViewModel : ObservableObject
    {
        private DocumentModel _document;
        private IEditorState _currentState;
        private readonly FileService _fileService;
        private bool _isWordWrapEnabled = false;

        public DocumentModel Document
        {
            get => _document;
            set => SetProperty(ref _document, value);
        }

        public string CurrentStateName => _currentState.Name;
        public string WindowTitle
        {
            get
            {
                string fileName = string.IsNullOrEmpty(Document.Name) ? "Untitled" : Document.Name;
                string unsavedStar = Document.Unsaved ? "*" : "";
                return $"{unsavedStar}{fileName} - drepPad";
            }
        }

        public bool IsWordWrapEnabled
        {
            get => _isWordWrapEnabled;
            set => SetProperty(ref _isWordWrapEnabled, value);
        }

        public bool IsReadOnly => _currentState is ReadOnlyState;

        private void Document_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DocumentModel.Name) || e.PropertyName == nameof(DocumentModel.Unsaved))
            {
                OnPropertyChanged(nameof(WindowTitle));
            }
        }
        public WpfCommand UndoCommand { get; }
        public WpfCommand RedoCommand { get; }
        public WpfCommand ToggleStateCommand { get; }
        public WpfCommand SaveCommand { get; }
        public WpfCommand SaveAsCommand { get; }
        public WpfCommand OpenCommand { get; }
        public WpfCommand NewCommand { get; }
        public WpfCommand ToggleReadOnlyCommand { get; }
        public WpfCommand ToggleWordWrapCommand { get; }

        public CommandManager CommandManager { get; }

        public EditorViewModel()
        {
            _fileService = new FileService();
            _document = new DocumentModel();
            _document.PropertyChanged += Document_PropertyChanged;

            CommandManager = new CommandManager(this);
            _currentState = new InsertState(this);

            UndoCommand = new DelegateCommand(
                p => CommandManager.Undo(),
                p => CommandManager.UndoStack.Count > 0
            );
            RedoCommand = new DelegateCommand(
                p => CommandManager.Redo(),
                p => CommandManager.RedoStack.Count > 0
            );

            ToggleStateCommand = new DelegateCommand(p => ToggleState());

            NewCommand = new DelegateCommand(OnNewExecuted);
            SaveCommand = new DelegateCommand(OnSaveExecuted, CanSaveExecute);
            SaveAsCommand = new DelegateCommand(OnSaveAsExecuted);
            OpenCommand = new DelegateCommand(OnOpenExecuted);

            ToggleReadOnlyCommand = new DelegateCommand(p => ToggleReadOnly());
            ToggleWordWrapCommand = new DelegateCommand(p => ToggleWordWrap());
        }

        public void SetState(IEditorState newState)
        {
            _currentState = newState;
            OnPropertyChanged(nameof(CurrentStateName));
        }

        public void ToggleState()
        {
            if (_currentState is InsertState)
                SetState(new OverwriteState(this));
            else if (_currentState is OverwriteState)
                SetState(new InsertState(this));
        }

        public void ToggleReadOnly()
        {
            if (_currentState is ReadOnlyState)
            {
                SetState(new InsertState(this));
            }
            else
            {
                SetState(new ReadOnlyState(this));
            }
            OnPropertyChanged(nameof(IsReadOnly));
        }

        public void ToggleWordWrap()
        {
            IsWordWrapEnabled = !IsWordWrapEnabled;
        }

        public void ExecuteTextCommand(dreppad.Command.ICommand textCommand)
        {
            CommandManager.ExecuteCommand(textCommand);
        }

        public void HandleTextInput(string textToInsert, int caretIndex)
        {
            _currentState.HandleTextInput(textToInsert, caretIndex);

            if (!(_currentState is ReadOnlyState))
            {
                Document.Cursor = caretIndex + textToInsert.Length;
            }
        }

        public void HandleDelete(int pos, int length)
        {
            _currentState.HandleDelete(pos, length);

            if (!(_currentState is ReadOnlyState))
            {
                if (pos >= 0) Document.Cursor = pos;
            }
        }

        public void HandlePaste(int pos, string text)
        {
            _currentState.HandlePaste(pos, text);

            if (!(_currentState is ReadOnlyState))
            {
                Document.Cursor = pos + text.Length;
            }
        }

        public void HandleCut(int pos, int length)
        {
            _currentState.HandleCut(pos, length);

            if (!(_currentState is ReadOnlyState))
            {
                if (pos >= 0) Document.Cursor = pos;
            }
        }

        private bool CanSaveExecute(object? parameter)
        {
            return Document.Unsaved;
        }

        private void OnSaveExecuted(object? parameter)
        {
            if (string.IsNullOrEmpty(Document.FilePath))
            {
                OnSaveAsExecuted(null);
                return;
            }
            try
            {
                _fileService.SaveFile(Document.FilePath!, Document.Text);
                Document.Unsaved = false;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        private void OnSaveAsExecuted(object? parameter)
        {
            string defaultName = string.IsNullOrEmpty(Document.Name) ? "Untitled" : Document.Name;
            string? newPath = _fileService.ShowSaveFileDialog($"{defaultName}.txt");

            if (newPath != null)
            {
                try
                {
                    _fileService.SaveFile(newPath, Document.Text);
                    Document.FilePath = newPath;
                    Document.Name = Path.GetFileNameWithoutExtension(newPath);
                    Document.Unsaved = false;
                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
        }

        private void OnOpenExecuted(object? parameter)
        {
            string? filePath = _fileService.ShowOpenFileDialog();
            if (filePath != null)
            {
                try
                {
                    string content = _fileService.ReadFile(filePath);

                    Document.Text = content;
                    Document.FilePath = filePath;
                    Document.Name = Path.GetFileNameWithoutExtension(filePath);
                    Document.Unsaved = false;
                    Document.Cursor = 0;

                    CommandManager.ClearHistory();

                }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            }
        }

        private void OnNewExecuted(object? parameter)
        {
            if (!HandleClosing())
            {
                return;
            }

            Document.Text = string.Empty;
            Document.FilePath = null;
            Document.Name = "Untitled";
            Document.Unsaved = false;
            Document.Cursor = 0;

            CommandManager.ClearHistory();
        }

        public bool HandleClosing()
        {
            if (!Document.Unsaved)
            {
                return true;
            }

            string message = $"Do you want to save any changes to \"{Document.Name}\"?";

            System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
                message,
                "Unsaved changes",
                System.Windows.MessageBoxButton.YesNoCancel,
                System.Windows.MessageBoxImage.Warning
            );

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                OnSaveExecuted(null);

                if (Document.Unsaved)
                {
                    return false;
                }
                return true;
            }
            else if (result == System.Windows.MessageBoxResult.No)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}