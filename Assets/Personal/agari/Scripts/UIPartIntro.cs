using DG.Tweening;
using UnityEngine;

public class UIPartIntro : MonoBehaviour
{
    [SerializeField] private float popDelay = 0.5f;
    [SerializeField] private float UIMoveHeight = 6f;    // 揺れ幅

    private Vector3 baseScale;   // Inspectorで決めた大きさ（0.75など）

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Start()
    {
        transform.localScale = Vector3.zero;
        transform.DOScale(baseScale, 0.4f)
            .SetEase(Ease.OutBack)
            .SetDelay(popDelay)
            .SetLink(gameObject)
            .OnComplete(StartFloat);
    }

    private void StartFloat()
    {
        RectTransform rect = GetComponent<RectTransform>();
        rect.DOAnchorPosY(rect.anchoredPosition.y + UIMoveHeight, 1.6f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }
}
