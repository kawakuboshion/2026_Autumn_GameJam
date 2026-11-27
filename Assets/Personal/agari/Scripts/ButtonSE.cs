using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSE : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip pushClip;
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
        PlaySE(hoverClip);
    }

    private void PlayPushSE()
    {
        PlaySE(pushClip);
    }

    // SEは AudioManager から鳴らす（シーンをまたいでも消えないため）
    private void PlaySE(AudioClip clip)
    {
        if (AudioManager.Instance == null)
        {
            return;
        }
        AudioManager.Instance.PlaySE(clip);
    }
}
