using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // タイトルのスタートボタン、リザルトのリトライボタン用
    public void GoToGame()
    {
        SceneManager.LoadScene("InGame");
    }

    // リザルトのタイトルへ戻るボタン用
    public void GoToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }

    // タイトルのEXITボタン用（エディタでは終了しないので Debug.Log で確認）
    public void QuitGame()
    {
        Debug.Log("QuitGame");
        Application.Quit();
    }
}
