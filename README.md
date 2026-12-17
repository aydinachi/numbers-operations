## Commands

| Command | What it does |
| --- | --- |
| `increment` | Adds 1 |
| `decrement` | Subtracts 1 |
| `double` | Multiplies the result by 2 |
| `randadd` | Adds a random number from 1 to 50 |
| `undo` | Reverts the latest operation that has not already been undone |
| `.` | Quits the program |

Commands are not case-sensitive. An unknown or empty command displays a message and leaves the result unchanged.

## Run the program

You need the .NET 10 SDK. From the project folder, run:

```powershell
dotnet run -- 1
```

The number after `--` is the initial value. If it is missing or is not a valid integer, the program displays a message and starts from `0`.

For example, starting from `1`, entering `increment`, `increment`, `increment`, `double`, `undo`, `undo` produces `2`, `3`, `4`, `8`, `4`, `3`.

## Run the tests

```powershell
dotnet test .\Tests\Program.Tests\Program.Tests.csproj
```

The tests cover the arithmetic commands, undoing their operations, invalid and empty input, and quitting with `.`.

## Project structure

- `Commands/` contains the individual command classes.
- `Interfaces/` contains the `ICommand` interface.
- `Services/` contains the command handler.
- `Tests/Program.Tests/` contains the xUnit tests.
