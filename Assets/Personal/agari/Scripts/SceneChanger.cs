using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // タイトルのスタートボタン、リザルトのリトライボタン用
    public void GoToGame()
    {
        SceneManager.LoadScene("agari");
    }

    // リザルトのタイトルへ戻るボタン用
    public void GoToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
