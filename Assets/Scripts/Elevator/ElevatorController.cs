using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls an individual elevator's request queue, movement,
/// door operations, and overall state.
/// </summary>
public class ElevatorController : MonoBehaviour
{
    #region References

    [SerializeField] private Transform[] floorPoints;
    [SerializeField] private ElevatorMovement movement;
    [SerializeField] private ElevatorDoor door;

    #endregion

    #region Settings

    [SerializeField] private float passengerWaitTime = 1.5f;

    #endregion

    #region Runtime

    private readonly List<ElevatorRequest> requestQueue = new();

    private ElevatorRequest activeRequest;
    private bool handlingArrival;

    #endregion

    #region Properties

    public ElevatorState State { get; private set; } = ElevatorState.Idle;
    public ElevatorDirection Direction { get; private set; } = ElevatorDirection.None;

    public int CurrentFloor { get; private set; }

    public bool IsIdle => State == ElevatorState.Idle;
    public bool IsMoving => State == ElevatorState.Moving;
    public bool HasPendingRequests => requestQueue.Count > 0;

    public int PendingRequestCount => requestQueue.Count;

    public ElevatorState CurrentState => State;
    public ElevatorDirection CurrentDirection => Direction;

    public int DestinationFloor =>
        movement.IsMoving ? movement.DestinationFloor : CurrentFloor;

    #endregion

    #region Unity Events

    private void Awake()
    {
        Debug.Assert(movement != null, "Movement component missing.");
        Debug.Assert(door != null, "Door component missing.");

        movement.ReachedDestination += OnReachedFloor;
        movement.FloorChanged += OnFloorChanged;
    }

    private void OnDestroy()
    {
        movement.ReachedDestination -= OnReachedFloor;
        movement.FloorChanged -= OnFloorChanged;
    }

    #endregion

    #region Movement Events

    private void OnFloorChanged(int floor)
    {
        CurrentFloor = floor;
    }

    private void OnReachedFloor()
    {
        if (handlingArrival)
            return;

        handlingArrival = true;
        StartCoroutine(HandleArrival());
    }

    #endregion

    #region Public API

    /// <summary>
    /// Adds a floor request to this elevator.
    /// Duplicate requests are ignored.
    /// </summary>
    public void AddRequest(ElevatorRequest request)
    {
        // Already at the requested floor.
        if (request.Floor == CurrentFloor && IsIdle)
        {
            if (!handlingArrival)
            {
                activeRequest = request;
                handlingArrival = true;
                StartCoroutine(HandleArrival());
            }

            return;
        }

        // Ignore duplicate requests.
        if (HasRequestForFloor(request.Floor))
            return;

        InsertRequest(request);

        if (IsIdle)
            StartNextRequest();
    }

    /// <summary>
    /// Returns true if this elevator is already travelling
    /// to, or queued for, the specified floor.
    /// </summary>
    public bool HasRequestForFloor(int floor)
    {
        if (IsMoving && DestinationFloor == floor)
            return true;

        foreach (ElevatorRequest request in requestQueue)
        {
            if (request.Floor == floor)
                return true;
        }

        return false;
    }

    #endregion

    #region Queue Management

    /// <summary>
    /// Inserts a request while preserving the elevator's
    /// current travel direction.
    /// </summary>
    private void InsertRequest(ElevatorRequest request)
    {
        if (requestQueue.Count == 0 || IsIdle)
        {
            requestQueue.Add(request);
            return;
        }

        if (Direction == ElevatorDirection.Up)
        {
            for (int i = 0; i < requestQueue.Count; i++)
            {
                if (request.Floor < requestQueue[i].Floor)
                {
                    requestQueue.Insert(i, request);
                    return;
                }
            }

            requestQueue.Add(request);
            return;
        }

        if (Direction == ElevatorDirection.Down)
        {
            for (int i = 0; i < requestQueue.Count; i++)
            {
                if (request.Floor > requestQueue[i].Floor)
                {
                    requestQueue.Insert(i, request);
                    return;
                }
            }

            requestQueue.Add(request);
        }
    }

    private void StartNextRequest()
    {
        if (requestQueue.Count == 0)
        {
            State = ElevatorState.Idle;
            Direction = ElevatorDirection.None;
            return;
        }

        activeRequest = requestQueue[0];
        requestQueue.RemoveAt(0);

        movement.MoveTo(
            floorPoints[activeRequest.Floor],
            activeRequest.Floor);

        Direction = activeRequest.Floor > CurrentFloor
            ? ElevatorDirection.Up
            : ElevatorDirection.Down;

        State = ElevatorState.Moving;
    }

    #endregion

    #region Door Handling

    private IEnumerator HandleArrival()
    {
        State = ElevatorState.DoorOpening;
        yield return door.Open();

        State = ElevatorState.DoorOpen;
        yield return new WaitForSeconds(passengerWaitTime);

        if (activeRequest?.SourceButton != null)
            activeRequest.SourceButton.SetPressed(false);

        activeRequest = null;

        State = ElevatorState.DoorClosing;
        yield return door.Close();

        State = ElevatorState.Idle;
        Direction = ElevatorDirection.None;

        handlingArrival = false;

        StartNextRequest();
    }

    #endregion
}