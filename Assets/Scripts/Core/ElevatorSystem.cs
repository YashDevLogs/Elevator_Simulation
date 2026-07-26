using UnityEngine;

/// <summary>
/// Entry point for all floor requests.
/// Delegates elevator selection to the scheduler.
/// </summary>
public class ElevatorSystem : MonoBehaviour
{
    #region References

    [SerializeField] private ElevatorScheduler scheduler;

    #endregion

    #region Public API

    /// <summary>
    /// Assigns an elevator to the given request.
    /// </summary>
    public void RequestElevator(ElevatorRequest request)
    {
        ElevatorController elevator =
            scheduler.GetBestElevator(request.Floor, request.Direction);

        if (elevator == null)
        {
            Debug.LogWarning("No elevator available.");
            return;
        }

        elevator.AddRequest(request);
    }

    #endregion
}