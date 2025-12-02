using dreppad.Model;

namespace dreppad.Command
{
    public class InsertCommand : ICommand
    {
        private readonly DocumentModel _document;
        private readonly int _pos;
        private readonly string _text;
        private int _actualPos;

        public InsertCommand(DocumentModel document, int pos, string text)
        {
            _document = document;
            _pos = pos;
            _text = text;
            _actualPos = pos;
        }

        public void Execute()
        {
            string currentText = _document.Text ?? string.Empty;
            int length = currentText.Length;
            if (_pos > length)
            {
                _actualPos = length;
            }
            else
            {
                _actualPos = _pos;
            }

            _document.Text = currentText.Insert(_actualPos, _text);
        }

        public void Undo()
        {
            _document.Text = _document.Text.Remove(_actualPos, _text.Length);
        }
    }
}