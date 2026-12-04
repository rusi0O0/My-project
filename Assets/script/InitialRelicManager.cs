using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class InitialRelicManager : MonoBehaviour
{
    [Header("抽選対象レリック")]
    public List<RelicData> relicPool = new List<RelicData>();

    [Header("レリック選択ボタン")]
    public Button[] relicButtons = new Button[3];

    [Header("レリック表示")]
    public TMP_Text[] relicNames = new TMP_Text[3];
    public TMP_Text[] relicDescriptions = new TMP_Text[3];
    public Image[] relicIcons = new Image[3];

    [Header("決定ボタン")]
    public Button confirmButton;

    // 抽選されたレリック
    private List<RelicData> selectedRelics = new List<RelicData>();

    // 現在選択されている番号
    private int selectedIndex = -1;

    // 選択状態の色
    private Color normalColor = Color.white;
    private Color selectedColor = new Color(1f, 0.85f, 0.4f);

    void Start()
    {
        confirmButton.interactable = false;

        DrawRelics();

        // ボタンのクリック処理を登録
        for (int i = 0; i < relicButtons.Length; i++)
        {
            int index = i;
            relicButtons[i].onClick.AddListener(
                () => SelectRelic(index)
            );
        }

        confirmButton.onClick.AddListener(ConfirmSelection);
    }

    // レリックを抽選する
    void DrawRelics()
    {
        selectedRelics.Clear();

        List<RelicData> candidates =
            new List<RelicData>(relicPool);

        for (int i = 0; i < relicButtons.Length; i++)
        {
            if (candidates.Count == 0)
                break;

            int randomIndex = Random.Range(0, candidates.Count);
            RelicData relic = candidates[randomIndex];

            if (relic == null)
                continue;

            selectedRelics.Add(relic);
            candidates.RemoveAt(randomIndex);

            relicNames[i].text = relic.relicName;
            relicDescriptions[i].text = relic.description;

            if (relic.icon != null)
            {
                relicIcons[i].sprite = relic.icon;
                relicIcons[i].enabled = true;
            }
            else
            {
                relicIcons[i].enabled = false;
            }

            relicButtons[i].image.color = normalColor;
            relicButtons[i].gameObject.SetActive(true);
        }
    }

    // レリックを選択
    void SelectRelic(int index)
    {
        if (index < 0 || index >= selectedRelics.Count)
            return;

        selectedIndex = index;

        // 全ボタンの色を初期化
        for (int i = 0; i < relicButtons.Length; i++)
        {
            relicButtons[i].image.color = normalColor;
        }

        // 選択したボタンだけ色を変更
        relicButtons[index].image.color = selectedColor;

        confirmButton.interactable = true;
    }

    // 選択したレリックを確定
    void ConfirmSelection()
    {
        if (selectedIndex < 0)
            return;

        if (RunManager.Instance == null)
        {
            Debug.LogError("RunManagerが見つかりません！");
            return;
        }

        RunManager.Instance.initialRelic =
            selectedRelics[selectedIndex];

        Debug.Log(
            "選択したレリック：" +
            selectedRelics[selectedIndex].relicName
        );

        SceneManager.LoadScene("ShopScene");
    }
}
