using System;
using System.Collections.Generic;
using NumberOperations.Commands;
using NumberOperations.Interfaces;

namespace NumberOperations.Services
{
    class CommandHandler
    {
        private int number;
        private Stack<ICommand> commandHistory;
        public CommandHandler(int number)
        {
            this.number = number;
            commandHistory = new Stack<ICommand>();
        }

        public void run()
        {
            Console.WriteLine("Starting number: " + number);

            while (true)
            {
                ICommand currentCommand = null;
                Console.Write("Enter command (increment, decrement, double, randadd, undo; enter '.' to quit): ");
                string command = Console.ReadLine();
                if (command?.Trim() == ".")
                {
                    break;
                }

                if (command?.ToLower() == "increment")
                {
                    currentCommand = new IncrementCommand();
                }
                else if (command?.ToLower() == "decrement")
                {
                    currentCommand = new DecrementCommand();
                }
                else if (command?.ToLower() == "double")
                {
                    currentCommand = new DoubleCommand();
                }
                else if (command?.ToLower() == "randadd")
                {
                    currentCommand = new RandomAddCommand();
                }
                else if (command?.ToLower() == "undo")
                {
                    if (commandHistory.Count > 0)
                    {
                        ICommand LastCommand = commandHistory.Pop();
                        number = LastCommand.Undo(number);
                        Console.WriteLine("Result: " + number);
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Nothing to undo. Result: " + number);
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Unknown Command.");
                    continue;
                }

                number = currentCommand.Execute(number);
                commandHistory.Push(currentCommand);
                Console.WriteLine("Result: " + number);
            }
        }
    }
}