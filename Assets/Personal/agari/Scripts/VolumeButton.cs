using UnityEngine;
using UnityEngine.UI;

public class VolumeButton : MonoBehaviour
{
    [SerializeField] private VolumeControl volumeControl;   
    [SerializeField] private int targetLevel = 5;           // 0〜5

    private Button myButton;

    private void Start()
    {
        myButton = GetComponent<Button>();
        myButton.onClick.AddListener(SetVolume);
    }

    private void SetVolume()
    {
        volumeControl.SetLevel(targetLevel);
    }
}
