using UnityEngine;
using UnityEngine.SceneManagement;

public class loadscene : MonoBehaviour
{
    // 移動先のシーン名
    public string sceneName;

    // ボタンから呼び出す
    public void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}