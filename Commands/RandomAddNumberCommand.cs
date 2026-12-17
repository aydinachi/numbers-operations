using NumberOperations.Interfaces;

namespace NumberOperations.Commands
{
    class RandomAddCommand : ICommand
    {
        private Random random = new Random();
        private int lastRandomNumber;
        public int Execute(int number)
        {
            lastRandomNumber = random.Next(1,51);
            return number + lastRandomNumber;
        }
        public int Undo(int number)
        {
            return number - lastRandomNumber;
        }
    }
}