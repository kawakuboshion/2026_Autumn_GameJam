using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// 残り時間を画面に表示する
/// </summary>
public class TimeView : MonoBehaviour
{
    [Tooltip("表示する時間を持っているTimeManager")]
    [SerializeField] private TimeManager timeManager;

    [Tooltip("残り時間を表示する文字")]
    [SerializeField] private TMP_Text remainingTimeText;

    [Tooltip("増えた時間を表示する文字")]
    [SerializeField] private TMP_Text addedTimeText;

    [Tooltip("演出の長さ(秒)")]
    [SerializeField, Min(0.1f)] private float duration = 1f;

    [Tooltip("演出で上に動く距離")]
    [SerializeField] private float moveDistance = 35f;

    private Vector2 addedTimeStartPosition;
    private Sequence addedTimeAnimation;

    private void Awake()
    {
        addedTimeStartPosition = addedTimeText.rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        addedTimeText.alpha = 0f;
        timeManager.TimeAdded += OnTimeAdded;
    }

    private void OnDisable()
    {
        timeManager.TimeAdded -= OnTimeAdded;
        addedTimeAnimation?.Kill();
    }

    private void Update()
    {
        remainingTimeText.text = FormatTime(timeManager.RemainingTime);
    }

    /// <summary>
    /// 時間を 秒2桁:小数1桁 の形にします。(例: 5.3秒 → 05:3)
    /// </summary>
    /// <param name="seconds">表示する時間(秒)</param>
    private static string FormatTime(float seconds)
    {
        int tenths = Mathf.FloorToInt(seconds * 10f);
        return $"{tenths / 10:00}:{tenths % 10}";
    }

    /// <summary>
    /// 時間が増えたときに演出を始める
    /// </summary>
    /// <param name="seconds">増えた時間(秒)</param>
    private void OnTimeAdded(float seconds)
    {
        //再生中ならキルする
        addedTimeAnimation?.Kill();

        addedTimeText.text = $"+{seconds:0}";
        PlayAddedTimeAnimation();
    }

    /// <summary>
    /// 文字を上に動かしながら、少しずつ透明にする
    /// </summary>
    private void PlayAddedTimeAnimation()
    {
        RectTransform rect = addedTimeText.rectTransform;
        rect.anchoredPosition = addedTimeStartPosition;
        addedTimeText.alpha = 1f;

        // 移動と透明にする動きを同時に再生する
        addedTimeAnimation = DOTween.Sequence()
            .Join(rect.DOAnchorPosY(addedTimeStartPosition.y + moveDistance, duration))
            .Join(addedTimeText.DOFade(0f, duration))
            .SetEase(Ease.Linear)
            .SetLink(gameObject);
    }
}
