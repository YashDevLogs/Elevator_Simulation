using TMPro;
using UnityEngine;

public class ElevatorDisplay : MonoBehaviour
{
    [SerializeField] private ElevatorController controller;

    [SerializeField] private TMP_Text floorText;

    [SerializeField] private TMP_Text stateText;

    private void Update()
    {
        floorText.text = $"Floor : {controller.CurrentFloor}";
        stateText.text = $"Status : {controller.CurrentState}";
    }
}