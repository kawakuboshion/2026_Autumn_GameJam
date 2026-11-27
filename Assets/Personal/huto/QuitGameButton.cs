using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class QuitGameButton : MonoBehaviour
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(QuitGame);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(QuitGame);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}