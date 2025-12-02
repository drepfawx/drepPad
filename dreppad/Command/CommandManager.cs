using dreppad.ViewModel;

namespace dreppad.Command
{
    public class CommandManager
    {
        private readonly Stack<ICommand> undoStack = new();
        private readonly Stack<ICommand> redoStack = new();

        private readonly EditorViewModel context;

        public CommandManager(EditorViewModel context)
        {
            this.context = context;
        }
        public IReadOnlyCollection<ICommand> UndoStack => undoStack;
        public IReadOnlyCollection<ICommand> RedoStack => redoStack;
        public void ExecuteCommand(ICommand cmd)
        {
            cmd.Execute();
            undoStack.Push(cmd);
            redoStack.Clear();
        }

        public void Undo()
        {
            if (undoStack.Count == 0) return;
            var cmd = undoStack.Pop();
            cmd.Undo();
            redoStack.Push(cmd);
        }
        public void Redo()
        {
            if (redoStack.Count == 0) return;
            var cmd = redoStack.Pop();
            cmd.Execute();
            undoStack.Push(cmd);
        }
        public void ClearHistory()
        {
            undoStack.Clear();
            redoStack.Clear();
        }
    }
}