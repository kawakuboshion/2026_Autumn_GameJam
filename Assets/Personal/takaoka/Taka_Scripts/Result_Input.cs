using UnityEngine;
using UnityEngine.UI;

public class Result_Input : MonoBehaviour
{
    [Header("Remaining Time")]
    [SerializeField] private Text _RemainingTime_Text;
    [SerializeField] private InputField _NameInput;
    [Header("Ranking Control")]
    [SerializeField] private Ranking_Control _Ranking_Control;

    [SerializeField] private float test = 10f;

    private float _remainingTime;
    private string _playerName;

    public void SetRemainingTime(float seconds)
    {
        _remainingTime = seconds;
        _RemainingTime_Text.text = $"{seconds:F2}";
    }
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
        //_Ranking_Control.UpdateRanking(_remainingTime, _playerName);

        _Ranking_Control.UpdateRanking(test, _playerName);
    }
    public void Test()
    {
        Debug.Log($"Player Name: {_playerName}, Remaining Time: {_remainingTime:F2}");
    }
}
