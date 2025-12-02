using dreppad.Model;
namespace dreppad.Command
{
    public class PasteCommand : ICommand
    {
        private readonly DocumentModel _document;
        private readonly int _pos;
        private readonly string _text;

        public PasteCommand(DocumentModel document, int pos, string text)
        {
            _document = document;
            _pos = pos;
            _text = text;
        }

        public void Execute()
        {
            _document.Text = _document.Text.Insert(_pos, _text);
        }

        public void Undo()
        {
            _document.Text = _document.Text.Remove(_pos, _text.Length);
        }
    }
}