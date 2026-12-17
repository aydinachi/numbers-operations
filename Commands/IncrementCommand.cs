using NumberOperations.Interfaces;

namespace NumberOperations.Commands
{  
    class IncrementCommand : ICommand
    {
        public int Execute(int number)
        {
            return number+1;
        }
        public int Undo(int number)
        {
            return number-1;
        }
    }
}