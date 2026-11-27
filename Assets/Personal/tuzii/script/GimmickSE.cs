using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ステージにあるギミック(ドアのボタン、ワープ、電気の壁)が動いたときに効果音を鳴らす
/// </summary>
public class GimmickSE : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private AudioSource seSource;

    [Tooltip("ドアのボタンを押したときに鳴らす効果音")]
    [SerializeField] private AudioClip gateButtonClip;

    [Tooltip("ワープが始まったときに鳴らす効果音")]
    [SerializeField] private AudioClip warpClip;

    [Tooltip("電気の壁でスタンしたときに鳴らす効果音")]
    [SerializeField] private AudioClip stunClip;

    // つないだイベントを外すための処理(ボタンも電気の壁も、ここにまとめて入れる)
    private readonly List<Action> unsubscribeActions = new List<Action>();

    // 今のステージにあるワープ(ステージが変わったら入れ替える)
    private WarpHole[] warpHoles = new WarpHole[0];
    private bool[] lastWarping = new bool[0];
    private int lastStageIndex = -1;

    private void Update()
    {
        // ギミックはステージごとに作り直されるので、ステージが変わったら探し直す
        int stageIndex = stageManager.StageIndex;
        if (stageIndex != lastStageIndex)
        {
            lastStageIndex = stageIndex;
            FindGimmicks();
        }

        CheckWarpStarted();
    }

    private void OnDisable()
    {
        UnsubscribeAll();
    }

    /// <summary>
    /// 今のステージにあるギミックを探す
    /// </summary>
    private void FindGimmicks()
    {
        UnsubscribeAll();

        foreach (GateButton button in FindObjectsByType<GateButton>())
        {
            button.OnPressed += OnGateButtonPressed;
            unsubscribeActions.Add(() => button.OnPressed -= OnGateButtonPressed);
        }

        warpHoles = FindObjectsByType<WarpHole>();
        lastWarping = new bool[warpHoles.Length];
        for (int i = 0; i < warpHoles.Length; i++)
        {
            lastWarping[i] = warpHoles[i].isWarping;
        }

        // 電気の壁にはイベントがないので、触れたことを知らせる見張り役を同じオブジェクトにつける
        foreach (LightningWall wall in FindObjectsByType<LightningWall>())
        {
            if (!wall.TryGetComponent(out LightningWallHitWatcher watcher))
            {
                watcher = wall.gameObject.AddComponent<LightningWallHitWatcher>();
            }
            watcher.Hit += OnLightningWallHit;
            unsubscribeActions.Add(() => watcher.Hit -= OnLightningWallHit);
        }
    }

    /// <summary>
    /// 前のステージのギミックとのつながりをまとめて外す
    /// </summary>
    private void UnsubscribeAll()
    {
        foreach (Action unsubscribe in unsubscribeActions)
        {
            unsubscribe();
        }
        unsubscribeActions.Clear();
    }

    /// <summary>
    /// 電気の壁に触れてスタンしたときに効果音を鳴らす
    /// </summary>
    private void OnLightningWallHit()
    {
        seSource.PlayOneShot(stunClip);
    }

    /// <summary>
    /// ドアのボタンが押されたときに効果音を鳴らす
    /// </summary>
    /// <param name="type">押されたボタンの種類(今は使わない)</param>
    private void OnGateButtonPressed(GateType type)
    {
        seSource.PlayOneShot(gateButtonClip);
    }

    /// <summary>
    /// ワープが始まったかを調べて、始まっていれば効果音を鳴らす
    /// </summary>
    private void CheckWarpStarted()
    {
        bool isStarted = false;

        for (int i = 0; i < warpHoles.Length; i++)
        {
            if (warpHoles[i] == null) continue;

            bool isWarping = warpHoles[i].isWarping;
            if (isWarping && !lastWarping[i])
            {
                isStarted = true;
            }
            lastWarping[i] = isWarping;
        }

        // 入口と出口が同じフレームで変わるので、何個変わっても1回だけ鳴らす
        if (isStarted)
        {
            seSource.PlayOneShot(warpClip);
        }
    }
}
