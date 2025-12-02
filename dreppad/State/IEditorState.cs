namespace dreppad.State
{
    public interface IEditorState
    {
        string Name { get; }
        void HandleTextInput(string textToInsert, int caretIndex);
        void HandleDelete(int pos, int length);
        void HandlePaste(int pos, string text);
        void HandleCut(int pos, int length);
    }
}