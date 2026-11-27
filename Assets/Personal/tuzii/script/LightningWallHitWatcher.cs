using System;
using UnityEngine;

/// <summary>
/// 電気の壁(LightningWall)にプレイヤーが触れたことを知らせる見張り役
/// GimmickSEが実行中に壁へつけるので、Inspectorでつける必要はない
/// </summary>
public class LightningWallHitWatcher : MonoBehaviour
{
    /// <summary>
    /// プレイヤーが壁に触れたときに通知する
    /// </summary>
    public event Action Hit;

    private void OnTriggerEnter(Collider other)
    {
        // LightningWallがスタンさせるときと同じ条件で知らせる
        if (other.gameObject.TryGetComponent(out Player _))
        {
            Hit?.Invoke();
        }
    }
}
