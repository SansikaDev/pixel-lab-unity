using System.Collections.Generic;

/// <summary>
/// One command in the program tree. Repeat uses body. If Wall Ahead uses body
/// for the wall branch and elseBody for the clear branch.
/// </summary>
public enum CommandKind
{
    Forward,
    TurnLeft,
    TurnRight,
    Repeat,
    IfWall,
}

public sealed class Command
{
    public CommandKind kind;
    public int repeatCount = 2;
    public bool hasElse;
    public readonly List<Command> body = new List<Command>();
    public readonly List<Command> elseBody = new List<Command>();
}
