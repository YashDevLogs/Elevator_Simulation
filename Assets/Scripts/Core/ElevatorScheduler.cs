using UnityEngine;

/// <summary>
/// Selects the most appropriate elevator for a floor request
/// based on movement direction, availability, and queue load.
/// </summary>
public class ElevatorScheduler : MonoBehaviour
{
    #region References

    [SerializeField] private ElevatorController[] elevators;

    #endregion

    #region Public API

    /// <summary>
    /// Returns the best elevator for the requested floor.
    /// </summary>
    public ElevatorController GetBestElevator(int requestedFloor, ElevatorDirection requestedDirection)
    {
        // Prefer an elevator already travelling toward the request.
        ElevatorController movingElevator =
            GetMovingElevator(requestedFloor, requestedDirection);

        if (movingElevator != null)
            return movingElevator;

        // Otherwise choose the nearest idle elevator.
        ElevatorController idleElevator =
            GetNearestIdleElevator(requestedFloor);

        if (idleElevator != null)
            return idleElevator;

        // Otherwise choose the least busy elevator.
        return GetLeastBusyElevator(requestedFloor);
    }

    #endregion

    #region Selection Rules

    /// <summary>
    /// Finds an elevator already moving toward the requested floor.
    /// </summary>
    private ElevatorController GetMovingElevator(int floor, ElevatorDirection direction)
    {
        foreach (ElevatorController elevator in elevators)
        {
            if (elevator.HasRequestForFloor(floor))
                continue;

            if (elevator.IsIdle)
                continue;

            if (elevator.CurrentDirection != direction)
                continue;

            if (direction == ElevatorDirection.Up)
            {
                if (floor >= elevator.CurrentFloor &&
                    floor <= elevator.DestinationFloor)
                {
                    return elevator;
                }
            }

            if (direction == ElevatorDirection.Down)
            {
                if (floor <= elevator.CurrentFloor &&
                    floor >= elevator.DestinationFloor)
                {
                    return elevator;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the closest idle elevator.
    /// </summary>
    private ElevatorController GetNearestIdleElevator(int floor)
    {
        ElevatorController best = null;
        int shortestDistance = int.MaxValue;

        foreach (ElevatorController elevator in elevators)
        {
            if (elevator.HasRequestForFloor(floor))
                continue;

            if (!elevator.IsIdle)
                continue;

            int distance = Mathf.Abs(elevator.CurrentFloor - floor);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                best = elevator;
            }
        }

        return best;
    }

    /// <summary>
    /// Returns the elevator with the smallest pending queue.
    /// </summary>
    private ElevatorController GetLeastBusyElevator(int requestedFloor)
    {
        ElevatorController best = elevators[0];

        foreach (ElevatorController elevator in elevators)
        {
            if (elevator.HasRequestForFloor(requestedFloor))
                continue;

            if (elevator.PendingRequestCount < best.PendingRequestCount)
            {
                best = elevator;
            }
        }

        return best;
    }

    #endregion
}