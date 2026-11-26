using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.UI;

public class Result_Input : MonoBehaviour
{
    [Header("Remaining Time")]
    [SerializeField] private Text _RemainingTime_Text;
    [SerializeField] private InputField _NameInput;
    [SerializeField] private Text _NewRecord_Text;
    [Header("Ranking Control")]
    [SerializeField] private Ranking_Control _Ranking_Control;
    [Header("Debug")]
    [SerializeField] private float test = 10f;

    private TimeManager _TimeManager;
    private void Awake()
    {
        _TimeManager = FindFirstObjectByType<TimeManager>();
        if (_TimeManager == null)
        {
            Debug.LogWarning("TimeManagerが見つかりませんでした。");
            return;
        }
        if (_Ranking_Control.Record_Time < _TimeManager.RemainingTime)
        {
            _NewRecord_Text.gameObject.SetActive(true);
        }
        SetRemainingTime(_TimeManager.RemainingTime);
    }

    private float _remainingTime;
    private string _playerName;

    //残り時間受け取り
    public void SetRemainingTime(float seconds)
    {
        _remainingTime = seconds;
        _RemainingTime_Text.text = $"{seconds:F2}";
    }
    //InputFieldを使って名前取得
    public void InputPlayerName()
    {
        _playerName = _NameInput.text;
        if(string.IsNullOrEmpty(_playerName))
        {
            _playerName = "ナナシノさん";
        }
        if(_playerName.Length > 10)
        {
            _playerName = _playerName.Substring(0, 10);
        }

        _NameInput.gameObject.SetActive(false);
        if(_TimeManager != null)
        {
            _Ranking_Control.UpdateRanking(_remainingTime, _playerName);
        }
        else
        {
            _Ranking_Control.UpdateRanking(test, _playerName);
        }
    }
    //public void Test()
    //{
    //    Debug.Log($"Player Name: {_playerName}, Remaining Time: {_remainingTime:F2}");
    //}
}
