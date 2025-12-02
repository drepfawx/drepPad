using System.Windows.Input;
using System.Windows;
using System.Windows.Controls;
using dreppad.ViewModel;

namespace dreppad.Helper
{
    public class KeyboardInputHandler
    {
        private readonly EditorViewModel _viewModel;
        private readonly TextBox _editorBox;

        public KeyboardInputHandler(EditorViewModel viewModel, TextBox editorBox)
        {
            _viewModel = viewModel;
            _editorBox = editorBox;
        }

        public void HandleTextInput(object sender, TextCompositionEventArgs e)
        {
            if (_viewModel.IsReadOnly) return;

            if (string.IsNullOrEmpty(e.Text) || e.Text == " ") return;

            e.Handled = true;

            int oldCaretIndex = _editorBox.CaretIndex;
            int selectionLength = _editorBox.SelectionLength;

            if (selectionLength > 0)
            {
                _viewModel.HandleDelete(oldCaretIndex, selectionLength);
            }
            _viewModel.HandleTextInput(e.Text, oldCaretIndex);
        }

        public void HandleKeyDown(object sender, KeyEventArgs e)
        {
            int start = _editorBox.SelectionStart;
            bool isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

            if (_viewModel.IsReadOnly && !isCtrl)
            {
                if (e.Key != Key.Left && e.Key != Key.Right && e.Key != Key.Up && e.Key != Key.Down && e.Key != Key.Home && e.Key != Key.End)
                {
                    e.Handled = true;
                }
                return;
            }

            if (e.Key == Key.Enter)
            {
                e.Handled = true;

                if (_editorBox.SelectionLength > 0)
                {
                    _viewModel.HandleDelete(start, _editorBox.SelectionLength);
                }
                _viewModel.HandleTextInput("\n", start);
            }
            else if (e.Key == Key.Back)
            {
                e.Handled = true;
                if (_editorBox.SelectionLength > 0)
                {
                    _viewModel.HandleDelete(start, _editorBox.SelectionLength);
                }
                else if (_editorBox.CaretIndex > 0)
                {
                    _viewModel.HandleDelete(_editorBox.CaretIndex - 1, 1);
                }
            }
            else if (e.Key == Key.Delete)
            {
                e.Handled = true;
                if (_editorBox.SelectionLength > 0)
                {
                    _viewModel.HandleDelete(start, _editorBox.SelectionLength);
                }
                else if (_editorBox.CaretIndex < _viewModel.Document.Text.Length)
                {
                    _viewModel.HandleDelete(_editorBox.CaretIndex, 1);
                }
            }
            else if (e.Key == Key.Space)
            {
                e.Handled = true;
                if (_editorBox.SelectionLength > 0)
                {
                    _viewModel.HandleDelete(start, _editorBox.SelectionLength);
                }
                _viewModel.HandleTextInput(" ", start);
            }
            else if (e.Key == Key.Tab)
            {
                e.Handled = true;
                if (_editorBox.SelectionLength > 0)
                {
                    _viewModel.HandleDelete(start, _editorBox.SelectionLength);
                }
                _viewModel.HandleTextInput("\t", start);
            }
            else if (e.Key == Key.Escape)
            {
                e.Handled = true;
            }

            else if (isCtrl)
            {
                if (e.Key == Key.Z)
                {
                    e.Handled = true;
                    if (_viewModel.UndoCommand.CanExecute(null)) _viewModel.UndoCommand.Execute(null);
                }
                else if (e.Key == Key.Y)
                {
                    e.Handled = true;
                    if (_viewModel.RedoCommand.CanExecute(null)) _viewModel.RedoCommand.Execute(null);
                }
                else if (e.Key == Key.V && Clipboard.ContainsText())
                {
                    e.Handled = true;
                    if (_editorBox.SelectionLength > 0) _viewModel.HandleDelete(start, _editorBox.SelectionLength);
                    _viewModel.HandlePaste(start, Clipboard.GetText());
                }
                else if (e.Key == Key.X)
                {
                    e.Handled = true;
                    if (_editorBox.SelectionLength > 0)
                    {
                        Clipboard.SetText(_editorBox.SelectedText);
                        _viewModel.HandleCut(start, _editorBox.SelectionLength);
                    }
                }
                else if (e.Key == Key.C) { }
                else if (e.Key == Key.S)
                {
                    e.Handled = true;
                    if (_viewModel.SaveCommand.CanExecute(null)) _viewModel.SaveCommand.Execute(null);
                }
                else if (e.Key == Key.O)
                {
                    e.Handled = true;
                    if (_viewModel.OpenCommand.CanExecute(null)) _viewModel.OpenCommand.Execute(null);
                }
                else if (e.Key == Key.N)
                {
                    e.Handled = true;
                    if (_viewModel.NewCommand.CanExecute(null)) _viewModel.NewCommand.Execute(null);
                }
                else if (e.Key == Key.A)
                {
                    e.Handled = true;
                    _editorBox.SelectionLength = 0;
                    _editorBox.CaretIndex = 0;
                    _editorBox.SelectAll();
                }
            }
        }
    }
}