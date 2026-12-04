using System.Collections.Generic;

/// <summary>
/// One visible row in the program list. Marker rows (Else, End) point at the
/// block that owns them so a tap removes that whole block.
/// </summary>
public sealed class ProgramLine
{
    public Command command;
    public string text;
    public int indent;
    public bool isHeader;
}

/// <summary>
/// The editable program: a tree of commands, the block the player is typing inside,
/// and the flattened lines shown in the list.
/// Forward, Turn, Repeat, and If each count as one command. Else and End do not.
/// </summary>
public sealed class ProgramModel
{
    public const int MinRepeatCount = 2;
    public const int MaxRepeatCount = 9;
    public const int MaxNesting = 2;

    readonly List<Command> root = new List<Command>();
    readonly List<EditFrame> frames = new List<EditFrame>();
    readonly List<ProgramLine> lines = new List<ProgramLine>();

    enum FrameKind
    {
        Repeat,
        IfThen,
        IfElse,
    }

    sealed class EditFrame
    {
        public FrameKind kind;
        public Command owner;
        public List<Command> list;
        public List<Command> parentList;
    }

    public int CommandCount { get; private set; }

    public bool InsideBlock
    {
        get { return frames.Count > 0; }
    }

    public bool CanEnd
    {
        get { return frames.Count > 0; }
    }

    public bool CanElse
    {
        get
        {
            if (frames.Count == 0)
                return false;
            EditFrame frame = frames[frames.Count - 1];
            return frame.kind == FrameKind.IfThen && !frame.owner.hasElse;
        }
    }

    public IReadOnlyList<Command> Root
    {
        get { return root; }
    }

    public IReadOnlyList<ProgramLine> Lines
    {
        get
        {
            RebuildLines();
            return lines;
        }
    }

    public bool TryAddForward(int limit, out string error)
    {
        return TryAddSimple(CommandKind.Forward, limit, out error);
    }

    public bool TryAddTurnLeft(int limit, out string error)
    {
        return TryAddSimple(CommandKind.TurnLeft, limit, out error);
    }

    public bool TryAddTurnRight(int limit, out string error)
    {
        return TryAddSimple(CommandKind.TurnRight, limit, out error);
    }

    public bool TryAddRepeat(int count, int limit, out string error)
    {
        if (frames.Count >= MaxNesting)
        {
            error = "Blocks can only be nested 2 levels deep.";
            return false;
        }

        if (!TryAddSimple(CommandKind.Repeat, limit, out error))
            return false;

        Command command = CurrentList()[CurrentList().Count - 1];
        command.repeatCount = ClampRepeat(count);
        EditFrame frame = new EditFrame();
        frame.kind = FrameKind.Repeat;
        frame.owner = command;
        frame.list = command.body;
        frame.parentList = ParentListOfNewest();
        frames.Add(frame);
        return true;
    }

    public bool TryAddIf(int limit, out string error)
    {
        if (frames.Count >= MaxNesting)
        {
            error = "Blocks can only be nested 2 levels deep.";
            return false;
        }

        if (!TryAddSimple(CommandKind.IfWall, limit, out error))
            return false;

        Command command = CurrentList()[CurrentList().Count - 1];
        EditFrame frame = new EditFrame();
        frame.kind = FrameKind.IfThen;
        frame.owner = command;
        frame.list = command.body;
        frame.parentList = ParentListOfNewest();
        frames.Add(frame);
        return true;
    }

    public bool TryAddElse(out string error)
    {
        if (frames.Count == 0 || frames[frames.Count - 1].kind == FrameKind.Repeat)
        {
            error = "Else only works inside If Wall Ahead.";
            return false;
        }

        EditFrame frame = frames[frames.Count - 1];
        if (frame.kind == FrameKind.IfElse)
        {
            error = "This If already has an Else.";
            return false;
        }

        frame.owner.hasElse = true;
        frame.kind = FrameKind.IfElse;
        frame.list = frame.owner.elseBody;
        error = null;
        return true;
    }

    public bool TryAddEnd(out string error)
    {
        if (frames.Count == 0)
        {
            error = "There is no block to close.";
            return false;
        }

        frames.RemoveAt(frames.Count - 1);
        error = null;
        return true;
    }

    /// <summary>
    /// Removes the last command in the open block. An empty open block is removed.
    /// An empty Else goes back to the wall branch instead of deleting the If.
    /// </summary>
    public void Undo()
    {
        if (frames.Count > 0)
        {
            EditFrame frame = frames[frames.Count - 1];
            if (frame.list.Count > 0)
            {
                frame.list.RemoveAt(frame.list.Count - 1);
                Recount();
                return;
            }

            if (frame.kind == FrameKind.IfElse)
            {
                frame.owner.hasElse = false;
                frame.kind = FrameKind.IfThen;
                frame.list = frame.owner.body;
                return;
            }

            frame.parentList.Remove(frame.owner);
            frames.RemoveAt(frames.Count - 1);
            Recount();
            return;
        }

        if (root.Count > 0)
            root.RemoveAt(root.Count - 1);
        Recount();
    }

    public void Clear()
    {
        root.Clear();
        frames.Clear();
        CommandCount = 0;
    }

    /// <summary>
    /// Removes one command. If it is a Repeat or If, its body goes with it.
    /// </summary>
    public void Delete(Command command)
    {
        if (command == null)
            return;
        if (!RemoveFrom(root, command))
            return;
        frames.RemoveAll(frame => !Contains(root, frame.owner));
        Recount();
    }

    bool TryAddSimple(CommandKind kind, int limit, out string error)
    {
        if (CommandCount >= limit)
        {
            error = "Command limit reached.";
            return false;
        }

        Command command = new Command();
        command.kind = kind;
        CurrentList().Add(command);
        Recount();
        error = null;
        return true;
    }

    List<Command> CurrentList()
    {
        if (frames.Count == 0)
            return root;
        return frames[frames.Count - 1].list;
    }

    // The new command was just appended to the list that was current BEFORE the new frame.
    // After TryAddSimple the frame is not pushed yet, so CurrentList is still the parent.
    List<Command> ParentListOfNewest()
    {
        return CurrentList();
    }

    static int ClampRepeat(int count)
    {
        if (count < MinRepeatCount)
            return MinRepeatCount;
        if (count > MaxRepeatCount)
            return MaxRepeatCount;
        return count;
    }

    void Recount()
    {
        CommandCount = Count(root);
    }

    static int Count(List<Command> list)
    {
        int total = 0;
        for (int i = 0; i < list.Count; i++)
        {
            total++;
            Command command = list[i];
            if (command.kind == CommandKind.Repeat)
                total += Count(command.body);
            else if (command.kind == CommandKind.IfWall)
                total += Count(command.body) + Count(command.elseBody);
        }
        return total;
    }

    void RebuildLines()
    {
        lines.Clear();
        Walk(root, 0, lines);
    }

    static void Walk(List<Command> list, int indent, List<ProgramLine> output)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Command command = list[i];
            ProgramLine header = new ProgramLine();
            header.command = command;
            header.indent = indent;
            header.text = Label(command);
            header.isHeader = true;
            output.Add(header);

            if (command.kind == CommandKind.Repeat)
            {
                Walk(command.body, indent + 1, output);
                output.Add(Marker(command, indent, "End"));
            }
            else if (command.kind == CommandKind.IfWall)
            {
                Walk(command.body, indent + 1, output);
                if (command.hasElse)
                {
                    output.Add(Marker(command, indent, "Else"));
                    Walk(command.elseBody, indent + 1, output);
                }
                output.Add(Marker(command, indent, "End"));
            }
        }
    }

    static ProgramLine Marker(Command command, int indent, string text)
    {
        ProgramLine line = new ProgramLine();
        line.command = command;
        line.indent = indent;
        line.text = text;
        line.isHeader = false;
        return line;
    }

    static string Label(Command command)
    {
        switch (command.kind)
        {
            case CommandKind.Forward:
                return "Forward";
            case CommandKind.TurnLeft:
                return "Turn Left";
            case CommandKind.TurnRight:
                return "Turn Right";
            case CommandKind.Repeat:
                return "Repeat " + command.repeatCount;
            default:
                return "If Wall Ahead";
        }
    }

    static bool RemoveFrom(List<Command> list, Command target)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == target)
            {
                list.RemoveAt(i);
                return true;
            }

            Command command = list[i];
            if (command.kind == CommandKind.Repeat && RemoveFrom(command.body, target))
                return true;
            if (command.kind == CommandKind.IfWall)
            {
                if (RemoveFrom(command.body, target) || RemoveFrom(command.elseBody, target))
                    return true;
            }
        }
        return false;
    }

    static bool Contains(List<Command> list, Command target)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == target)
                return true;
            Command command = list[i];
            if (command.kind == CommandKind.Repeat && Contains(command.body, target))
                return true;
            if (command.kind == CommandKind.IfWall)
            {
                if (Contains(command.body, target) || Contains(command.elseBody, target))
                    return true;
            }
        }
        return false;
    }
}
