using System.Collections.Generic;

public enum StepKind
{
    Move,
    Bump,
    Turn,
    Loop,
    Branch,
    Goal,
    Trap,
    Done,
}

public struct StepResult
{
    public StepKind kind;
    public Command command;

    public static StepResult Make(StepKind kind, Command command)
    {
        StepResult result;
        result.kind = kind;
        result.command = command;
        return result;
    }
}

/// <summary>
/// Runs a program one step at a time. A step is one Forward, Turn, Repeat, or If.
/// The body of a loop starts on the following step, so the Repeat line can be highlighted first.
/// When a loop body finishes with runs still left, the next step only restarts the loop.
/// </summary>
public sealed class ProgramRunner
{
    readonly IWorld world;
    readonly List<Frame> stack = new List<Frame>();
    IReadOnlyList<Command> root;
    bool finished;

    public Command Current { get; private set; }

    public ProgramRunner(IWorld world)
    {
        this.world = world;
    }

    public void Begin(IReadOnlyList<Command> program)
    {
        root = program;
        stack.Clear();
        stack.Add(new Frame(program, null, false, 1));
        finished = false;
        Current = null;
    }

    public StepResult Step()
    {
        if (finished || root == null)
        {
            finished = true;
            Current = null;
            return StepResult.Make(StepKind.Done, null);
        }

        while (stack.Count > 0)
        {
            Frame frame = stack[stack.Count - 1];
            if (frame.index >= frame.commands.Count)
            {
                if (frame.isLoop && frame.loopsLeft > 1)
                {
                    frame.loopsLeft--;
                    frame.index = 0;
                    Current = frame.owner;
                    return StepResult.Make(StepKind.Loop, frame.owner);
                }

                stack.RemoveAt(stack.Count - 1);
                continue;
            }

            Command command = frame.commands[frame.index];
            frame.index++;
            Current = command;

            switch (command.kind)
            {
                case CommandKind.Forward:
                    if (!world.TryMoveForward())
                        return StepResult.Make(StepKind.Bump, command);
                    if (world.IsOnTrap())
                    {
                        finished = true;
                        return StepResult.Make(StepKind.Trap, command);
                    }
                    if (world.IsOnGoal() && world.HasEnoughBerries())
                    {
                        finished = true;
                        return StepResult.Make(StepKind.Goal, command);
                    }
                    return StepResult.Make(StepKind.Move, command);

                case CommandKind.TurnLeft:
                    world.TurnLeft();
                    return StepResult.Make(StepKind.Turn, command);

                case CommandKind.TurnRight:
                    world.TurnRight();
                    return StepResult.Make(StepKind.Turn, command);

                case CommandKind.Repeat:
                    if (command.body.Count == 0)
                        return StepResult.Make(StepKind.Loop, command);
                    stack.Add(new Frame(command.body, command, true, command.repeatCount));
                    return StepResult.Make(StepKind.Loop, command);

                case CommandKind.IfWall:
                    IReadOnlyList<Command> branch = world.WallAhead() ? command.body : command.elseBody;
                    if (branch.Count == 0)
                        return StepResult.Make(StepKind.Branch, command);
                    stack.Add(new Frame(branch, command, false, 1));
                    return StepResult.Make(StepKind.Branch, command);
            }
        }

        finished = true;
        Current = null;
        return StepResult.Make(StepKind.Done, null);
    }

    sealed class Frame
    {
        public readonly IReadOnlyList<Command> commands;
        public readonly Command owner;
        public readonly bool isLoop;
        public int index;
        public int loopsLeft;

        public Frame(IReadOnlyList<Command> commands, Command owner, bool isLoop, int loopsLeft)
        {
            this.commands = commands;
            this.owner = owner;
            this.isLoop = isLoop;
            this.loopsLeft = loopsLeft;
        }
    }
}
