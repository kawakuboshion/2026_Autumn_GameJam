using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSE : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private AudioSource seSource;   // SE用のAudioSource（OutputはSEグループ）
    [SerializeField] private AudioClip hoverClip;    // マウスを乗せたときのSE
    [SerializeField] private AudioClip pushClip;     // 押したときのSE

    private Button myButton;

    private void Start()
    {
        myButton = GetComponent<Button>();
        myButton.onClick.AddListener(PlayPushSE);
    }

    // マウスが乗った瞬間に呼ばれる
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (myButton.interactable == false)
        {
            return;
        }
        seSource.PlayOneShot(hoverClip);
    }

    private void PlayPushSE()
    {
        seSource.PlayOneShot(pushClip);
    }
}
