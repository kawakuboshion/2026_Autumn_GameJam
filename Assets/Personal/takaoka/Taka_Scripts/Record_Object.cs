using System.IO;
using TMPro;
using UnityEngine;

public class Record_Object : MonoBehaviour
{
    [Header("Record Object")]
    [SerializeField] private TextMeshProUGUI _Rank_Text;
    [SerializeField] private TextMeshProUGUI _Seconds_Text;
    [SerializeField] private TextMeshProUGUI _Player_Name_Text;
    private string SavePath;
    public int Rank { get; private set; }
    public float Seconds { get; private set; }
    public string Player_Name { get; private set; }
    private void Awake()
    {
        if (_Rank_Text == null) _Rank_Text = this.gameObject.transform.Find("Rank").GetComponent<TextMeshProUGUI>();
        if(_Player_Name_Text == null) _Player_Name_Text = this.gameObject.transform.Find("Name").GetComponent<TextMeshProUGUI>();
        if(_Seconds_Text == null) _Seconds_Text = this.gameObject.transform.Find("Time").GetComponent<TextMeshProUGUI>();

        Seconds = float.Parse(_Seconds_Text.text.Replace("s", ""));
        Player_Name = _Player_Name_Text.text;
    }
   
    //追加される時,初期設定時に呼ばれる
    public void SetRecord(int rank, string player_Name, float seconds)
    {
        Player_Name = player_Name;
        Seconds = seconds;

        this.Rank = rank;
        this.Player_Name = player_Name;
        this.Seconds = seconds;

        SetRank(rank);
        _Player_Name_Text.text = player_Name;
        _Seconds_Text.text = $"{seconds.ToString("F2")}s";
    }
    //順位表示設定
    public void SetRank(int rank)
    {
        this.Rank = rank;
        switch(rank)
        {
            case 1:
                _Rank_Text.color = Color.yellow;
                _Rank_Text.text = $"{rank}st";
                break;
            case 2:
                _Rank_Text.color = Color.gray;
                _Rank_Text.text = $"{rank}nd";
                break;
            case 3:
                _Rank_Text.color = new Color(0.8f, 0.5f, 0.2f);
                _Rank_Text.text = $"{rank}rd";
                break;
            default:
                _Rank_Text.color = Color.white;
                _Rank_Text.text = $"{rank}th";
                break;
        }
    }
}
