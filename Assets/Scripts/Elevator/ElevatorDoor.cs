using System.Collections;
using UnityEngine;

/// <summary>
/// Handles opening and closing animations for elevator doors.
/// </summary>
public class ElevatorDoor : MonoBehaviour
{
    #region References

    [Header("References")]
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;

    #endregion

    #region Settings

    [Header("Movement")]
    [SerializeField] private float openDistance = 0.48f;
    [SerializeField] private float animationDuration = 2f;

    #endregion

    #region Runtime

    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;

    private Vector3 leftOpenPos;
    private Vector3 rightOpenPos;

    #endregion

    #region Unity Events

    private void Awake()
    {
        leftClosedPos = leftDoor.localPosition;
        rightClosedPos = rightDoor.localPosition;

        leftOpenPos = leftClosedPos + Vector3.left * openDistance;
        rightOpenPos = rightClosedPos + Vector3.right * openDistance;
    }

    #endregion

    #region Public API

    public IEnumerator Open()
    {
        yield return MoveDoors(leftOpenPos, rightOpenPos);
    }

    public IEnumerator Close()
    {
        yield return MoveDoors(leftClosedPos, rightClosedPos);
    }

    #endregion

    #region Animation

    private IEnumerator MoveDoors(Vector3 leftTarget, Vector3 rightTarget)
    {
        Vector3 leftStart = leftDoor.localPosition;
        Vector3 rightStart = rightDoor.localPosition;

        float duration = animationDuration;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / animationDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            leftDoor.localPosition = Vector3.Lerp(leftStart, leftTarget, t);
            rightDoor.localPosition = Vector3.Lerp(rightStart, rightTarget, t);

            yield return null;
        }

        leftDoor.localPosition = leftTarget;
        rightDoor.localPosition = rightTarget;
    }

    #endregion
}