using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
public class Button_OnMouse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Button Scale Animation Settings")]
    [SerializeField] private float _Scale_Up_Size = 1.2f;
    [SerializeField] private float _Scale_Down_Size = 1.0f;
    [SerializeField] private float _Scale_Up_Duration = 0.2f;
    public void OnPointerEnter(PointerEventData eventData)
    {
        DOTween.Sequence()
            .Append(transform.DOScale(Vector3.one * _Scale_Up_Size, _Scale_Up_Duration).SetEase(Ease.OutBack))
            .Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DOTween.Sequence()
            .Append(transform.DOScale(Vector3.one * _Scale_Down_Size, _Scale_Up_Duration).SetEase(Ease.OutBack))
            .Play();
    }
}
