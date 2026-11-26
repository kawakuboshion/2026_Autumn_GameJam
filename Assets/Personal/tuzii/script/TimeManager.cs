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
    /// ステージをクリアしたときに足す時間
    /// </summary>
    private const float StageClearBonusTime = 10f;

    /// <summary>
    /// 初期の制限時間
    /// </summary>
    [SerializeField, Min(1f)] private float initialTimeLimit = 10f;

    private State state = State.Stopped;

    private readonly List<float> lapTimes = new List<float>();
    private float lastLapElapsedTime;

    //アクションでタイムが0になった時の処理おいておきます。
    public event Action TimeUp;

    /// <summary>
    /// 制限時間が増えたときに通知する (引数は増えた秒数)
    /// </summary>
    public event Action<float> TimeAdded;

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
    /// ステージごとのクリア時間
    /// </summary>
    public IReadOnlyList<float> LapTimes => lapTimes.AsReadOnly();

    private void Update()
    {
        if (state != State.Running) return;

        ElapsedTime += Time.deltaTime;

        if (ElapsedTime >= TimeLimit)
        {
            NotifyTimeUp();
        }
    }

    /// <summary>
    /// タイム計測を開始する (計測中に呼んだ場合は最初からやり直し)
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
    /// 計測を一時停止する
    /// </summary>
    public void Pause()
    {
        if (state == State.Running)
        {
            state = State.Paused;
        }
    }

    /// <summary>
    /// 一時停止した計測を再開する
    /// </summary>
    public void Resume()
    {
        if (state == State.Paused)
        {
            state = State.Running;
        }
    }

    /// <summary>
    /// ステージがクリアされたときの処理 停止中は何もしません
    /// </summary>
    public void OnStageCleared()
    {
        if (state == State.Stopped) return;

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
        TimeAdded?.Invoke(seconds);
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
