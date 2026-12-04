using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("抽選対象キャラクター")]
    public CharacterData[] characterPool;

    [Header("キャラクター表示")]
    public Button[] characterButtons;
    public Image[] characterImages;
    public TMP_Text[] characterNames;
    public TMP_Text[] characterDescriptions;
    [Header("出発ボタン")]
    public Button startButton;
    [Header("選択時の色")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    // 抽選されたキャラクター
    private List<CharacterData> selectedCharacters =
        new List<CharacterData>();

    private int selectedIndex = -1;

    void Start()
    {
        DrawCharacters();

        startButton.interactable = false;
        startButton.onClick.AddListener(HireAndStart);

        for (int i = 0; i < characterButtons.Length; i++)
        {
            int index = i;

            characterButtons[i].onClick.AddListener(
                () => SelectCharacter(index)
            );
        }
    }

    // キャラクターを抽選する
    void DrawCharacters()
    {
        selectedCharacters.Clear();

        List<CharacterData> candidates =
            new List<CharacterData>(characterPool);

        for (int i = 0; i < characterButtons.Length; i++)
        {
            if (candidates.Count == 0)
            {
                characterButtons[i].gameObject.SetActive(false);
                continue;
            }

            int randomIndex = Random.Range(0, candidates.Count);

            CharacterData character = candidates[randomIndex];

            candidates.RemoveAt(randomIndex);
            selectedCharacters.Add(character);

            characterNames[i].text = character.characterName;
            characterDescriptions[i].text = character.description;
            characterImages[i].sprite = character.icon;

            characterButtons[i].gameObject.SetActive(true);
        }
    }

    // キャラクター選択
    void SelectCharacter(int index)
    {
        if (index < 0 || index >= selectedCharacters.Count)
            return;

        selectedIndex = index;
        startButton.interactable = true;

        // すべてのボタンを通常色に戻す
        for (int i = 0; i < characterButtons.Length; i++)
        {
            characterButtons[i].image.color = normalColor;
        }

        // 選択したボタンだけ色を変更
        characterButtons[index].image.color = selectedColor;

        Debug.Log(
            selectedCharacters[selectedIndex].characterName +
            "を選択しました！"
        );
    }
    void HireAndStart()
    {
        if (selectedIndex < 0)
            return;

        if (PartyManager.Instance == null)
        {
            Debug.LogError("PartyManagerが見つかりません！");
            return;
        }

        CharacterData selectedCharacter =
            selectedCharacters[selectedIndex];

        bool added = PartyManager.Instance.AddCharacter(
            selectedCharacter.characterPrefab
        );

        if (!added)
            return;

        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
}
