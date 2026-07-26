using TMPro;
using UnityEngine;

public class ElevatorInfoPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ElevatorController controller;

    [SerializeField] private TMP_Text floorText;

    [SerializeField] private Transform directionArrow;

    private void Update()
    {
        UpdateFloor();
        UpdateDirection();
    }

    private void UpdateFloor()
    {
        floorText.text = controller.CurrentFloor.ToString();
    }

    private void UpdateDirection()
    {
        switch (controller.CurrentDirection)
        {
            case ElevatorDirection.Up:
                directionArrow.gameObject.SetActive(true);
                directionArrow.localRotation = Quaternion.Euler(0f, 0f, 0f);
                break;

            case ElevatorDirection.Down:
                directionArrow.gameObject.SetActive(true);
                directionArrow.localRotation = Quaternion.Euler(0f, 0f, 180f);
                break;

            default:
                directionArrow.gameObject.SetActive(false);
                break;
        }
    }
}