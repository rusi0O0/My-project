using UnityEngine;

public class RunManager : MonoBehaviour
{
    [Header("難易度")]
    public Difficulty currentDifficulty;

    [Header("ステージ進行")]
    public int currentStage = 1;
    public int maxStage = 5;

    [Header("所持金")]
    public int currentMoney = 0;
    [Header("初期レリック")]
    public RelicData initialRelic;
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
        Endless
    }
    private void Awake()
    {
        // すでにRunManagerが存在する場合
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // このオブジェクトを共有インスタンスにする
        Instance = this;

        // シーンを移動しても破棄しない
        DontDestroyOnLoad(gameObject);
    }
    // 難易度に応じて最大ステージ数を設定
    public void SetDifficulty(Difficulty difficulty)
    {
        currentDifficulty = difficulty;

        switch (difficulty)
        {
            case Difficulty.Easy:
                maxStage = 5;
                break;

            case Difficulty.Normal:
                maxStage = 7;
                break;

            case Difficulty.Hard:
                maxStage = 10;
                break;

            case Difficulty.Endless:
                maxStage = -1;
                break;
        }

        currentStage = 1;
    }

    public static RunManager Instance;
}
