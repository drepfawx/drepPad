using System;
using System.Windows;
using System.Windows.Input;
using System.ComponentModel;
using dreppad.ViewModel;
using dreppad.Model;
using dreppad.Helper;

namespace dreppad.View
{
    public partial class MainWindow : Window
    {
        private EditorViewModel ViewModel => (EditorViewModel)DataContext;
        private readonly KeyboardInputHandler _inputHandler;

        public MainWindow()
        {
            InitializeComponent();
            _inputHandler = new KeyboardInputHandler(ViewModel, EditorBox);

            EditorBox.PreviewTextInput += _inputHandler.HandleTextInput;
            EditorBox.PreviewKeyDown += _inputHandler.HandleKeyDown;

            this.Closing += MainWindow_Closing;
            this.ContentRendered += MainWindow_ContentRendered;

            if (ViewModel.Document is INotifyPropertyChanged documentModel)
            {
                documentModel.PropertyChanged += Document_PropertyChanged;
                EditorBox.Text = ViewModel.Document.Text;
            }

            EditorBox.CaretIndex = ViewModel.Document.Cursor;
        }

        private void MainWindow_ContentRendered(object sender, EventArgs e)
        {
            EditorBox.Focus();
            this.ContentRendered -= MainWindow_ContentRendered;
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            bool canClose = ViewModel.HandleClosing();

            if (!canClose)
            {
                e.Cancel = true;
            }
        }

        private void Document_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DocumentModel.Text))
            {
                EditorBox.Text = ViewModel.Document.Text;
            }

            if (e.PropertyName == nameof(DocumentModel.Text) || e.PropertyName == nameof(DocumentModel.Cursor))
            {
                int desiredCaretIndex = ViewModel.Document.Cursor;

                if (desiredCaretIndex >= 0 && desiredCaretIndex <= EditorBox.Text.Length)
                {
                    EditorBox.CaretIndex = desiredCaretIndex;
                }
                else
                {
                    EditorBox.CaretIndex = EditorBox.Text.Length;
                }
            }
        }

        private void Menu_Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}