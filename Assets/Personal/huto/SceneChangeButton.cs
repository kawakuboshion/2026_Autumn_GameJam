using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChangeButton : MonoBehaviour
{
    [SerializeField] private string _sceneName;
    public void Start()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(SceneChange);
    }

    private void SceneChange()
    {
        FadeManager.Instance.FadePanel(false,() =>
        {
            SceneManager.LoadScene(_sceneName);
            FadeManager.Instance.FadePanel(true);
        });
    }
}
