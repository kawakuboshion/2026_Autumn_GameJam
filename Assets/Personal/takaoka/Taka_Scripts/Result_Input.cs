using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class Result_Input : MonoBehaviour
{
    private const int MaxPlayerNameLength = 10;

    [Header("Remaining Time")]
    [SerializeField] private TextMeshProUGUI _Score_Time_Text;
    [SerializeField] private InputField _NameInput;
    [SerializeField] private Image _NewRecord_Image;
    [Header("New Record Animation")]
    [SerializeField] private float _NewRecord_Animation_Max = 0.3f;
    [SerializeField] private float _NewRecord_Animation_Min = 0.2f;
    [SerializeField] private float _NewRecord_Animation_Duration = 0.5f;
    [SerializeField] private float _CycleDuration = 2.0f;
    [SerializeField, Range(0f, 1f)] private float _Saturation = 0.8f; 
    [SerializeField, Range(0f, 1f)] private float _Value = 1.0f;
    [SerializeField] private Scrollbar _Scrollbar;
    [Header("BackButton")]
    [SerializeField] private Button _BackButton;
    [Header("Ranking Control")]
    [SerializeField] private Ranking_Control _Ranking_Control;
    [Header("Time Manager")]
    [SerializeField] private TimeManager _TimeManager;
    [Header("SE")]
    [SerializeField] private AudioSource _AudioSource;
    [SerializeField] private AudioClip _Input_SE;
    [Header("Debug")]
    [SerializeField] private float test = 10f;

    private Tween _NewRecord_Animation;
    private Tween _Rainbow_Time;
    private float _remainingTime;
    private string _playerName;
    private void Awake()
    {
        _NameInput.onValidateInput = (_, _, character) => char.IsLetterOrDigit(character) ? character : '\0';
    }

    private void Start()
    {
        UpdateRemainingTime();
    }
    private void Update()
    { 
        if (!_NameInput.IsActive() && EventSystem.current.currentSelectedGameObject != _Scrollbar.gameObject)
        {
            EventSystem.current.SetSelectedGameObject(_Scrollbar.gameObject);
        }
        if(_NameInput.IsActive() && !_NameInput.isFocused)
        {
            _NameInput.ActivateInputField();
        }
    }
    //残り時間受け取り
    private void SetRemainingTime(float seconds)
    {
        _remainingTime = seconds;
        _Score_Time_Text.text = $"{seconds:F2}";
    }
    //残り時間更新
    private void UpdateRemainingTime()
    {
        if (_TimeManager == null)
        {
            Debug.LogWarning("TimeManagerが見つかりませんでした。");
            if (_Ranking_Control.Record_Time < test)
            {
                Display_NewRecord();
            }
            else
            {
                Hide_NewRecord();
            }
            SetRemainingTime(test);
            return;
        }
        if (_Ranking_Control.Record_Time < _TimeManager.RemainingTime)
        {
            Display_NewRecord();
        }
        else
        {
            Hide_NewRecord();
        }
       
        SetRemainingTime(_TimeManager.RemainingTime);
    }
    //新記録の文字表示アニメーション
    private void Display_NewRecord()
    {
        _NewRecord_Image.gameObject.SetActive(true);
        _NewRecord_Animation = DOTween.Sequence()
            .Append(_NewRecord_Image.transform.DOScale(Vector3.one * _NewRecord_Animation_Min, _NewRecord_Animation_Duration))
            .Append(_NewRecord_Image.transform.DOScale(Vector3.one * _NewRecord_Animation_Max, _NewRecord_Animation_Duration))
            .SetLoops(-1, LoopType.Yoyo);
        float hue = 0f;
        _Rainbow_Time = DOTween.To(() => hue,x =>
        {
            hue = x;
            Color c = Color.HSVToRGB(hue, _Saturation, _Value);
            c.a = _Score_Time_Text.color.a;
            _Score_Time_Text.color = c;
        },1f, _CycleDuration)
        .SetEase(Ease.Linear)
        .SetLoops(-1, LoopType.Restart);
    }
    private void Hide_NewRecord()
    {
        _NewRecord_Animation?.Kill();
        _Rainbow_Time?.Kill();
        _NewRecord_Image.gameObject.SetActive(false);
        _NewRecord_Image.transform.localScale = Vector3.one * _NewRecord_Animation_Max;
        _Score_Time_Text.color = Color.green;
    }
    //InputFieldを使って名前取得
    public void InputPlayerName()
    {
        if(_AudioSource != null && _Input_SE != null)
        {
            _AudioSource.PlayOneShot(_Input_SE);
        }
        _playerName = string.Concat(_NameInput.text.Where(char.IsLetterOrDigit).Take(MaxPlayerNameLength));
        if(string.IsNullOrEmpty(_playerName))
        {
            if(Random.Range(0,10) > 2)
            {
                _playerName = "ナナシノさん";
            }
            else
            {
                _playerName = "NANASHINO";
            }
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
    public void Back_Button()
    {
        _NameInput.gameObject.SetActive(true);
        _NameInput.text = "";
        UpdateRemainingTime();

    }
    //public void Test()
    //{
    //    Debug.Log($"Player Name: {_playerName}, Remaining Time: {_remainingTime:F2}");
    //}
}
