using NumberOperations.Commands;
using NumberOperations.Services;

namespace Program.Tests;

public class CommandTests
{
    [Fact]
    public void IncrementCommand_executes_and_undoes()
    {
        var command = new IncrementCommand();

        Assert.Equal(6, command.Execute(5));
        Assert.Equal(4, command.Undo(5));
    }

    [Fact]
    public void DecrementCommand_executes_and_undoes()
    {
        var command = new DecrementCommand();

        Assert.Equal(4, command.Execute(5));
        Assert.Equal(6, command.Undo(5));
    }

    [Fact]
    public void DoubleCommand_executes_and_undoes_an_even_value()
    {
        var command = new DoubleCommand();

        Assert.Equal(10, command.Execute(5));
        Assert.Equal(5, command.Undo(10));
    }

    [Fact]
    public void RandomAddCommand_adds_a_number_in_range_and_undoes_it()
    {
        var command = new RandomAddCommand();

        var result = command.Execute(20);

        Assert.InRange(result, 21, 70);
        Assert.Equal(20, command.Undo(result));
    }

    [Fact]
    public void Run_reports_invalid_and_empty_commands()
    {
        var originalInput = Console.In;
        var originalOutput = Console.Out;
        using var input = new LinesThenThrowReader("invalid", "");
        using var output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            Assert.Throws<InputCompleteException>(() => new CommandHandler(0).run());
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        Assert.Equal(2, output.ToString().Split("Unknown Command.").Length - 1);
    }

    [Fact]
    public void Run_exits_when_dot_is_entered()
    {
        var originalInput = Console.In;
        var originalOutput = Console.Out;
        using var input = new StringReader(".\n");
        using var output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            new CommandHandler(0).run();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        Assert.DoesNotContain("Unknown Command.", output.ToString());
    }

    private sealed class LinesThenThrowReader : TextReader
    {
        private readonly Queue<string> lines;

        public LinesThenThrowReader(params string[] lines)
        {
            this.lines = new Queue<string>(lines);
        }

        public override string? ReadLine()
        {
            if (lines.Count == 0)
            {
                throw new InputCompleteException();
            }

            return lines.Dequeue();
        }
    }

    private sealed class InputCompleteException : Exception
    {
    }
}
