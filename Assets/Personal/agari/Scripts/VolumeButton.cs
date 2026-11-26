using UnityEngine;
using UnityEngine.UI;

public class VolumeButton : MonoBehaviour
{
    [SerializeField] private VolumeControl volumeControl;   // ボタンに付けたら、VolumeControl を入れる
    [SerializeField] private int targetLevel = 4;           // 0=0% 1=25% 2=50% 3=75% 4=100%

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
