using UnityEngine;
using UnityEngine.UI;

public class FloorButton : MonoBehaviour
{
    [SerializeField] private ElevatorSystem elevatorSystem;

    [SerializeField] private int floor;

    [SerializeField] private ElevatorDirection direction;

    [SerializeField] private Image buttonImage;

    [SerializeField] private ButtonVisualConfig visuals;

    private bool isPressed;

    public void PressButton()
    {
        if (isPressed)
            return;

        isPressed = true;

        SetPressed(true);

        elevatorSystem.RequestElevator(
            new ElevatorRequest(floor, direction, this));
    }

   public void SetPressed(bool pressed)
{
    isPressed = pressed;

    buttonImage.sprite = pressed
        ? visuals.PressedSprite
        : visuals.NormalSprite;
}
}