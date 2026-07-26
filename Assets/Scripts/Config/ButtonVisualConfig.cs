using UnityEngine;

[CreateAssetMenu(fileName = "ButtonVisualConfig",
                 menuName = "Elevator/Button Visual Config")]
public class ButtonVisualConfig : ScriptableObject
{
    public Sprite NormalSprite;
    public Sprite PressedSprite;
}