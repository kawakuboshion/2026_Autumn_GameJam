using UnityEngine;
using UnityEngine.UI;

public class Result_Display : MonoBehaviour
{
    [Header("Remaining Time")]
    [SerializeField] private Text _RemainingTime_Text;
    
    public void SetRemainingTime(int seconds)
    {
        _RemainingTime_Text.text = $"{seconds}";
    }
}
