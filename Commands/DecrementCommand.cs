using NumberOperations.Interfaces;

namespace NumberOperations.Commands
{
    class DecrementCommand : ICommand
    {
        public int Execute(int number)
        {
            return number-1;
        }
        public int Undo(int number)
        {
            return number+1;
        }
    }
}