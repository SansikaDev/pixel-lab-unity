/// <summary>
/// What the program runner is allowed to ask the grid. Rendering stays outside this interface.
/// </summary>
public interface IWorld
{
    bool WallAhead();
    bool TryMoveForward();
    void TurnLeft();
    void TurnRight();
    bool IsOnGoal();
    bool IsOnTrap();
    /// <summary>True when the explorer has picked at least as many berries as the level asks for.</summary>
    bool HasEnoughBerries();
}
