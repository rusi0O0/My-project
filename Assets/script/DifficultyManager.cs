using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DifficultyManager : MonoBehaviour
{
    public Button endlessButton;

    // 難易度
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
        Endless
    }

    public static Difficulty selectedDifficulty;

    void Start()
    {
        // HARDクリア済みならENDLESSを解放
        bool isHardCleared = PlayerPrefs.GetInt("HardCleared", 0) == 1;

        endlessButton.interactable = isHardCleared;
    }


    public void SelectDifficulty(int difficulty)
    {
        selectedDifficulty = (Difficulty)difficulty;

        // RunManagerへ難易度を渡す
        RunManager.Difficulty runDifficulty =
            (RunManager.Difficulty)difficulty;

        RunManager.Instance.SetDifficulty(runDifficulty);

        // 初期固有レリック選択画面へ移動
        SceneManager.LoadScene("initialrelicscene");
    }

}