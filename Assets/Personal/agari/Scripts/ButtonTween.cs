using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 透明ボタンに付けて、target の画像を動かす
public class ButtonTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform target;     // 動かす画像
    [SerializeField] private float shrinkRate = 0.9f;  // ホバー時にどこまで小さくするか（元の大きさに対する割合）

    private Vector3 baseScale;   // 元の大きさ（0.75など）
    private Tween scaleTween;

    private void Awake()
    {
        baseScale = target.localScale;
    }

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(PlayPush);
    }

    // ホバー：少し小さくして元に戻す
    public void OnPointerEnter(PointerEventData eventData)
    {
        target.localScale = baseScale;
        SetTween(target.DOScale(baseScale * shrinkRate, 0.1f).SetLoops(2, LoopType.Yoyo));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetTween(target.DOScale(baseScale, 0.1f));
    }

    // 押したら弾む
    private void PlayPush()
    {
        target.localScale = baseScale;
        SetTween(target.DOPunchScale(baseScale * 0.15f, 0.25f));
    }

    // 前の動きを止めて、新しい動きに入れ替える
    private void SetTween(Tween tween)
    {
        if (scaleTween != null)
        {
            scaleTween.Kill();
        }
        scaleTween = tween.SetLink(target.gameObject);
    }
}
