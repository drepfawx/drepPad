using dreppad.Model;

namespace dreppad.Command
{
    public class DeleteCommand : ICommand
    {
        private readonly DocumentModel _document;
        private readonly int _pos;
        private readonly int _length;
        private string _backup = "";
        public DeleteCommand(DocumentModel document, int pos, int length)
        {
            _document = document;
            _pos = pos;
            _length = length;
        }

        public void Execute()
        {
            int actualLength = System.Math.Min(_length, _document.Text.Length - _pos);
            if (actualLength <= 0) return;

            _backup = _document.Text.Substring(_pos, actualLength);
            _document.Text = _document.Text.Remove(_pos, actualLength);
        }

        public void Undo()
        {
            _document.Text = _document.Text.Insert(_pos, _backup);
        }
    }
}