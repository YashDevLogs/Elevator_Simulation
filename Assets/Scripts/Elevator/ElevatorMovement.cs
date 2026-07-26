using System;
using UnityEngine;

/// <summary>
/// Handles elevator movement between floors and notifies
/// listeners when floors are reached or the destination is reached.
/// </summary>
public class ElevatorMovement : MonoBehaviour
{
    #region References

    [SerializeField] private Transform[] floorPoints;

    #endregion

    #region Settings

    [SerializeField] private float moveSpeed = 2f;

    #endregion

    #region Runtime

    private Transform targetFloor;
    private int lastReportedFloor = -1;

    #endregion

    #region Properties

    public bool IsMoving { get; private set; }

    public int DestinationFloor { get; private set; }

    #endregion

    #region Events

    public event Action ReachedDestination;
    public event Action<int> FloorChanged;

    #endregion

    #region Public API

    /// <summary>
    /// Starts moving the elevator to the given floor.
    /// </summary>
    public void MoveTo(Transform floor, int floorNumber)
    {
        targetFloor = floor;
        DestinationFloor = floorNumber;
        IsMoving = true;
    }

    #endregion

    #region Unity Events

    private void Update()
    {
        if (!IsMoving || targetFloor == null)
            return;

        Vector3 targetPosition = new Vector3(
            transform.position.x,
            targetFloor.position.y,
            transform.position.z);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime);

        CheckCurrentFloor();

        if (Mathf.Abs(transform.position.y - targetFloor.position.y) < 0.01f)
        {
            transform.position = targetPosition;

            IsMoving = false;
            targetFloor = null;

            ReachedDestination?.Invoke();
        }
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Detects when the elevator reaches a floor while moving.
    /// </summary>
    private void CheckCurrentFloor()
    {
        for (int i = 0; i < floorPoints.Length; i++)
        {
            if (Mathf.Abs(transform.position.y - floorPoints[i].position.y) < 0.05f)
            {
                if (lastReportedFloor != i)
                {
                    lastReportedFloor = i;
                    FloorChanged?.Invoke(i);
                }

                return;
            }
        }
    }

    #endregion
}