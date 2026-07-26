using UnityEngine;

public class ElevatorRequest
{
    public int Floor { get; private set; }

    public ElevatorDirection Direction { get; private set; }

    public FloorButton SourceButton { get; private set; }

    public ElevatorRequest(int floor, ElevatorDirection direction, FloorButton sourceButton)
    {
        Floor = floor;
        Direction = direction;
        SourceButton = sourceButton;
    }
}