using System;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    /// <summary>
    /// 計測の状態
    /// </summary>
    private enum State
    {
        Stopped,
        Running,
        Paused
    }

    /// <summary>
    /// ステージをクリアしたときに足す時間(秒)
    /// </summary>
    private const float StageClearBonusTime = 10f;

    /// <summary>
    /// 初期の制限時間(秒)
    /// </summary>
    [SerializeField, Min(1f)] private float initialTimeLimit = 10f;

    private State state = State.Stopped;

    private readonly List<float> lapTimes = new List<float>();

    // 前回クリアした時点の経過時間
    private float lastLapElapsedTime;

    /// <summary>
    /// 時間切れになったときに通知します
    /// </summary>
    public event Action TimeUp;

    //タイムはゲットできるようにしたい、セットはこの中で

    /// <summary>
    /// 経過時間
    /// </summary>
    public float ElapsedTime { get; private set; }

    /// <summary>
    /// 制限時間
    /// </summary>
    public float TimeLimit { get; private set; }

    /// <summary>
    /// 残り時間
    /// </summary>
    public float RemainingTime => Mathf.Max(0f, TimeLimit - ElapsedTime);

    /// <summary>
    /// ステージごとのクリア時間(秒)。先頭がステージ1です
    /// </summary>
    public IReadOnlyList<float> LapTimes => lapTimes.AsReadOnly();

    private void Update()
    {
        if (state != State.Running)
        {
            return;
        }

        ElapsedTime += Time.deltaTime;

        if (ElapsedTime >= TimeLimit)
        {
            NotifyTimeUp();
        }
    }

    /// <summary>
    /// タイム計測を開始します。計測中に呼んだ場合は最初からやり直します
    /// </summary>
    public void StartMeasurement()
    {
        ElapsedTime = 0f;
        TimeLimit = initialTimeLimit;
        lapTimes.Clear();
        lastLapElapsedTime = 0f;
        state = State.Running;
    }

    /// <summary>
    /// 計測を一時停止します
    /// </summary>
    public void Pause()
    {
        if (state == State.Running)
        {
            state = State.Paused;
        }
    }

    /// <summary>
    /// 一時停止した計測を再開します
    /// </summary>
    public void Resume()
    {
        if (state == State.Paused)
        {
            state = State.Running;
        }
    }

    /// <summary>
    /// ステージがクリアされたときの処理です。停止中は何もしません
    /// </summary>
    public void OnStageCleared()
    {
        if (state == State.Stopped)
        {
            return;
        }

        CreateLap();
        AddTime(StageClearBonusTime);
    }

    /// <summary>
    /// タイム計測を終了する
    /// </summary>
    public void StopMeasurement()
    {
        state = State.Stopped;
    }

    /// <summary>
    /// ラップタイムとして登録します(ステージごとのタイム計測)
    /// </summary>
    private void CreateLap()
    {
        lapTimes.Add(ElapsedTime - lastLapElapsedTime);
        lastLapElapsedTime = ElapsedTime;
    }

    /// <summary>
    /// 制限時間を足します
    /// </summary>
    /// <param name="seconds">足す時間(秒)</param>
    private void AddTime(float seconds)
    {
        TimeLimit += seconds;
    }

    /// <summary>
    /// 時間切れの処理をします
    /// </summary>
    private void NotifyTimeUp()
    {
        ElapsedTime = TimeLimit;
        StopMeasurement();

        // 受け取る側が計測をやり直せるように、停止した後で通知する
        TimeUp?.Invoke();
    }
}
