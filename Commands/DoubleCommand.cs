using NumberOperations.Interfaces;

namespace NumberOperations.Commands
{
    class DoubleCommand : ICommand
    {
        public int Execute(int number)
        {
            return number*2;
        }
        public int Undo(int number)
        {
            return number/2;
        }
    }
}