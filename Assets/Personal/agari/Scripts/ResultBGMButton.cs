using UnityEngine;

public class ResultBGMButton : MonoBehaviour
{
    // ボタンの OnClick から呼ぶ
    public void PlayResultBGM()
    {
        // タイトルシーンを通らずに再生したときは AudioManager がないので何もしない
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayResultBGM();
        }
    }
}
