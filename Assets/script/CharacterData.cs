using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCharacter",
    menuName = "Game/Character Data"
)]
public class CharacterData : ScriptableObject
{
    [Header("基本情報")]
    public string characterName;

    public string role;

    [TextArea(2, 4)]
    public string description;

    [Header("表示画像")]
    public Sprite icon;

    [Header("キャラクター本体")]
    public GameObject characterPrefab;
}
