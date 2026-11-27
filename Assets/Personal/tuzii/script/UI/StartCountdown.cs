using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ゲーム開始前にカウントダウンの画像を順に表示し、最後の「スタート」で計測を始める
/// </summary>
public class StartCountdown : MonoBehaviour
{
    /// <summary>
    /// カウントダウンの1回分の表示 (画像と、画面の中央から見た表示位置)
    /// </summary>
    [Serializable]
    private struct CountdownStep
    {
        [Tooltip("表示する画像")]
        public Sprite sprite;

        [Tooltip("画面の中央から見た表示位置")]
        public Vector2 position;
    }

    [Tooltip("「スタート」で計測を始めるTimeManager")]
    [SerializeField] private TimeManager timeManager;

    [Tooltip("上から表示する順に入れる。最後の1つがスタート")]
    [SerializeField] private CountdownStep[] countdownSteps = new CountdownStep[4];

    [Tooltip("画像を表示するImage")]
    [SerializeField] private Image countdownImage;

    [Tooltip("1枚を表示する時間")]
    [SerializeField, Min(0.1f)] private float interval = 1f;

    [Tooltip("表示し始めの大きさ")]
    [SerializeField, Min(1f)] private float startScale = 1.5f;

    [Tooltip("元の大きさまで縮む時間")]
    [SerializeField, Min(0.01f)] private float shrinkDuration = 0.3f;

    [Tooltip("スタートが消えるまでの時間")]
    [SerializeField, Min(0.01f)] private float fadeOutDuration = 0.5f;

    [Tooltip("動きを止めるための参照")]
    [SerializeField] private Player _player;

    [Tooltip("カウントダウンを始めるときに鳴らす効果音")]
    [SerializeField] private AudioClip countdownClip;

    private Vector3 baseScale;
    private Sequence countdownAnimation;

    // カウントダウンの演出を再生中かどうか
    public bool IsPlaying => countdownAnimation != null && countdownAnimation.IsActive();

    private void Awake()
    {
        baseScale = countdownImage.rectTransform.localScale;
        countdownImage.enabled = false;
    }

    private void OnDisable()
    {
        countdownAnimation?.Kill();
    }

    /// <summary>
    /// カウントダウンを始める
    /// </summary>
    public void Play()
    {
        if (countdownSteps.Length == 0)
        {
            Debug.LogError("カウントダウンの画像が1枚も設定されていません。", this);
            return;
        }

        countdownAnimation?.Kill();
        countdownAnimation = CreateCountdownAnimation();

        AudioManager.Instance.PlaySE(countdownClip);
    }

    /// <summary>
    /// すべての画像を順に表示する
    /// </summary>
    private Sequence CreateCountdownAnimation()
    {
        RectTransform rect = countdownImage.rectTransform;
        int lastIndex = countdownSteps.Length - 1;

        float holdDuration = Mathf.Max(0f, interval - shrinkDuration);

        Sequence sequence = DOTween.Sequence();
        for (int index = 0; index <= lastIndex; index++)
        {
            int stepIndex = index;
            sequence.AppendCallback(() => ShowStep(stepIndex));

            if (index == lastIndex)
            {
                sequence.AppendCallback(StartGame);
            }

            sequence.Append(rect.DOScale(baseScale, shrinkDuration)
                .From(baseScale * startScale, false)
                .SetEase(Ease.OutBack));
            sequence.AppendInterval(holdDuration);
        }

        sequence.Append(countdownImage.DOFade(0f, fadeOutDuration));

        return sequence
            .OnComplete(HideImage)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    /// <summary>
    /// 画像と位置を差し替え、大きめの状態で表示する
    /// </summary>
    /// <param name="stepIndex">表示する番号</param>
    private void ShowStep(int stepIndex)
    {
        CountdownStep step = countdownSteps[stepIndex];
        RectTransform rect = countdownImage.rectTransform;

        // 画像ごとに大きさが違うので、元の画素数の大きさにする
        countdownImage.sprite = step.sprite;
        countdownImage.SetNativeSize();
        rect.anchoredPosition = step.position;
        rect.localScale = baseScale * startScale;

        Color color = countdownImage.color;
        color.a = 1f;
        countdownImage.color = color;

        countdownImage.enabled = true;
    }

    private void HideImage()
    {
        countdownImage.enabled = false;
        countdownImage.rectTransform.localScale = baseScale;
    }

    private void StartGame()
    {
        timeManager.StartMeasurement();
        _player.IsPlaying = true;
    }
}
