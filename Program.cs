using System;
using System.Collections.Generic;
using NumberOperations.Services;

namespace NumberOperations
{
    class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length != 1 || !int.TryParse(args[0], out int number))
            {
                Console.Out.WriteLine("Initial value not specified correctly. One input value expected. Using default value.");
                number = 0;
            }

            CommandHandler handler = new CommandHandler(number);
            handler.run();
        }
    }
}
