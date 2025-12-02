using dreppad.ViewModel;

namespace dreppad.State
{
    public class ReadOnlyState : IEditorState
    {
        public string Name => "READ-ONLY";
        private readonly EditorViewModel context;
        public ReadOnlyState(EditorViewModel context)
        {
            this.context = context;
        }
        public void HandleTextInput(string textToInsert, int caretIndex) { }
        public void HandleDelete(int pos, int length) { }
        public void HandlePaste(int pos, string text) { }
        public void HandleCut(int pos, int length) { }
    }
}