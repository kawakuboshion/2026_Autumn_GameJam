using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// タイトルの起動演出（約1.5秒）とIdle
public class TitleIntro : MonoBehaviour
{
    [SerializeField] private Image keyVisual;   // キービジュ
    [SerializeField] private List<RectTransform> uiParts = new List<RectTransform> { };   // 出す順
    [SerializeField] private CanvasGroup buttonGroup;   // 透明ボタンの親
    [SerializeField] private float floatHeight = 6f;    // Idleの揺れ幅

    private void Start()
    {
        buttonGroup.blocksRaycasts = false;   // 演出中は押せない

        // キービジュ：フェードインしながら少し縮む
        keyVisual.color = new Color(1f, 1f, 1f, 0f);
        keyVisual.rectTransform.localScale = Vector3.one * 1.08f;

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Insert(0f, keyVisual.DOFade(1f, 0.8f));
        sequence.Insert(0f, keyVisual.rectTransform.DOScale(1f, 0.8f));

        // パーツ：0.15秒ずつずらしてポップイン
        for (int i = 0; i < uiParts.Count; i++)
        {
            uiParts[i].localScale = Vector3.zero;
            sequence.Insert(0.5f + 0.15f * i, uiParts[i].DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        }

        sequence.OnComplete(StartIdle);
    }

    private void StartIdle()
    {
        buttonGroup.blocksRaycasts = true;

        // パーツ：ずらしながら上下にふわふわ
        for (int i = 0; i < uiParts.Count; i++)
        {
            RectTransform part = uiParts[i];
            part.DOAnchorPosY(part.anchoredPosition.y + floatHeight, 1.6f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetDelay(0.25f * i)
                .SetLink(part.gameObject);
        }
    }
}
