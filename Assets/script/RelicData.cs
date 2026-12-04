using UnityEngine;

[CreateAssetMenu(
    fileName = "NewRelic",
    menuName = "Game/Relic Data"
)]
public class RelicData : ScriptableObject
{
    [Header("基本情報")]
    public string relicName;
    [TextArea(2, 4)]
    public string description;

    [Header("アイコン")]
    public Sprite icon;
}
