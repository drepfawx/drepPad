using dreppad.ViewModel;
using dreppad.Command;

namespace dreppad.State
{
    public class OverwriteState : IEditorState
    {
        public string Name => "OVERWRITE";
        private readonly EditorViewModel context;
        public OverwriteState(EditorViewModel context)
        {
            this.context = context;
        }
        public void HandleTextInput(string textToInsert, int caretIndex)
        {
            if (context.Document.Text.Length > caretIndex)
            {
                var delCmd = new DeleteCommand(context.Document, caretIndex, 1);
                context.ExecuteTextCommand(delCmd);
            }
            var insCmd = new InsertCommand(context.Document, caretIndex, textToInsert);
            context.ExecuteTextCommand(insCmd);
        }
        public void HandleDelete(int pos, int length)
        {
            var delCmd = new DeleteCommand(context.Document, pos, length);
            context.ExecuteTextCommand(delCmd);
        }
        public void HandlePaste(int pos, string text)
        {
            var pasteCmd = new PasteCommand(context.Document, pos, text);
            context.ExecuteTextCommand(pasteCmd);
        }
        public void HandleCut(int pos, int length)
        {
            HandleDelete(pos, length);
        }
    }
}