using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Result_Input : MonoBehaviour
{
    [Header("Remaining Time")]
    [SerializeField] private Text _RemainingTime_Text;
    [SerializeField] private InputField _NameInput;
    [SerializeField] private Text _NewRecord_Text;
    [SerializeField] private Scrollbar _Scrollbar;
    [Header("BackButton")]
    [SerializeField] private Button _BackButton;
    [Header("Ranking Control")]
    [SerializeField] private Ranking_Control _Ranking_Control;
    [Header("Debug")]
    [SerializeField] private float test = 10f;

    private TimeManager _TimeManager;
    private void Awake()
    {
        _TimeManager = FindFirstObjectByType<TimeManager>();

        UpdateRremainingTime();
    }
    private void Update()
    {
        var keyboard = Keyboard.current;
        //if (!_NameInput.IsActive())
        //{
        //    if (keyboard.f1Key.wasPressedThisFrame)
        //    {
        //        _NameInput.gameObject.SetActive(true);
        //        _NameInput.text = "";
        //        UpdateRremainingTime();
        //    }
        //}
        if (!_NameInput.IsActive() && EventSystem.current.currentSelectedGameObject != _Scrollbar.gameObject)
        {
            EventSystem.current.SetSelectedGameObject(_Scrollbar.gameObject);
        }
        if(_NameInput.IsActive() && !_NameInput.isFocused)
        {
            _NameInput.ActivateInputField();
        }
    }
    private float _remainingTime;
    private string _playerName;

    //残り時間受け取り
    private void SetRemainingTime(float seconds)
    {
        _remainingTime = seconds;
        _RemainingTime_Text.text = $"{seconds:F2}";
    }
    //残り時間更新
    private void UpdateRremainingTime()
    {
        if (_TimeManager == null)
        {
            Debug.LogWarning("TimeManagerが見つかりませんでした。");
            if (_Ranking_Control.Record_Time < test)
            {
                _NewRecord_Text.gameObject.SetActive(true);
            }
            else
            {
                _NewRecord_Text.gameObject.SetActive(false);
            }
            SetRemainingTime(test);
            return;
        }
        if (_Ranking_Control.Record_Time < _TimeManager.RemainingTime)
        {
            _NewRecord_Text.gameObject.SetActive(true);
        }
        else
        {
            _NewRecord_Text.gameObject.SetActive(false);
        }
        SetRemainingTime(_TimeManager.RemainingTime);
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
        _BackButton.gameObject.SetActive(true);
    }
    //public void Test()
    //{
    //    Debug.Log($"Player Name: {_playerName}, Remaining Time: {_remainingTime:F2}");
    //}
}
