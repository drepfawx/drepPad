using dreppad.ViewModel;
using dreppad.Command;

namespace dreppad.State
{
    public class InsertState : IEditorState
    {
        public string Name => "INSERT";
        private readonly EditorViewModel context;
        public InsertState(EditorViewModel context)
        {
            this.context = context;
        }
        public void HandleTextInput(string textToInsert, int caretIndex)
        {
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