using UnityEngine;

public enum Direction
{
    North = 0,
    East = 1,
    South = 2,
    West = 3,
}

/// <summary>
/// Facing helpers. Angle 0 points the robot's nose up (north). Right turns rotate clockwise.
/// </summary>
public static class Directions
{
    public static Direction TurnLeft(Direction facing)
    {
        return (Direction)(((int)facing + 3) % 4);
    }

    public static Direction TurnRight(Direction facing)
    {
        return (Direction)(((int)facing + 1) % 4);
    }

    public static Vector2Int Step(Direction facing)
    {
        switch (facing)
        {
            case Direction.North:
                return new Vector2Int(0, 1);
            case Direction.East:
                return new Vector2Int(1, 0);
            case Direction.South:
                return new Vector2Int(0, -1);
            default:
                return new Vector2Int(-1, 0);
        }
    }

    public static float Angle(Direction facing)
    {
        return -90f * (int)facing;
    }

    public static Direction FromChar(char facing)
    {
        switch (facing)
        {
            case 'N':
                return Direction.North;
            case 'S':
                return Direction.South;
            case 'W':
                return Direction.West;
            default:
                return Direction.East;
        }
    }
}
