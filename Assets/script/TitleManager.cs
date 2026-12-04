using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    // ゲームスタート
    public void GameStart()
    {
        SceneManager.LoadScene("DifficultyScene");
    }

    // ゲーム終了
    public void GameExit()
    {
        Application.Quit();
    }
    public void BackToTitle()
    {
        SceneManager.LoadScene("titlescene");
    }
}