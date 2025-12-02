namespace dreppad.Command
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}