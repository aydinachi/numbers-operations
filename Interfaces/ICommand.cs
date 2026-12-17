namespace NumberOperations.Interfaces
{
    interface ICommand
    {
        int Execute(int number);
        int Undo(int number);
    }
}