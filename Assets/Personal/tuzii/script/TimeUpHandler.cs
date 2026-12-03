using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 時間切れになったときの処理をする
/// </summary>
public class TimeUpHandler : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Player player;

    [Tooltip("時間切れのときに表示する画像")]
    [SerializeField] private GameObject timeUpImage;

    [Tooltip("タイトルへ誘導するボタン")]
    [SerializeField] private GameObject titleButton;

    [Tooltip("画像が大きくなって出てくるまでの長さ")]
    [SerializeField, Min(0.1f)] private float showDuration = 0.5f;

    private Tween showAnimation;

    private void Awake()
    {
        timeUpImage.SetActive(false);
        titleButton.SetActive(false);
    }

    private void OnEnable()
    {
        timeManager.TimeUp += HandleTimeUp;
    }

    private void OnDisable()
    {
        timeManager.TimeUp -= HandleTimeUp;
        showAnimation?.Kill();
    }

    private void HandleTimeUp()
    {
        // 時間切れのあとにゴールへ入れないように、先に操作を止める
        player.IsPlaying = false;
        AudioManager.Instance.PlayGameoverBGM();

        Transform imageTransform = timeUpImage.transform;
        imageTransform.localScale = Vector3.zero;
        timeUpImage.SetActive(true);

        showAnimation = imageTransform.DOScale(Vector3.one, showDuration)
            .SetEase(Ease.OutBack)
            .SetLink(timeUpImage)
            .OnComplete(() => titleButton.SetActive(true));
    }
}
