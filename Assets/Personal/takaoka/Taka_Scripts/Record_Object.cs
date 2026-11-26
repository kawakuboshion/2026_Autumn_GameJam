using UnityEngine;
using UnityEngine.UI;

public class Record_Object : MonoBehaviour
{
    public int rank { get; private set; }
    public float seconds { get; private set; }
    public string player_Name { get; private set; }
    [SerializeField] private Text _Rank_Text;
    [SerializeField] private Text _Seconds_Text;
    [SerializeField] private Text _Player_Name_Text;

    private void Awake()
    {
        _Rank_Text = this.gameObject.transform.Find("Rank").GetComponent<Text>();
        _Player_Name_Text = this.gameObject.transform.Find("Name").GetComponent<Text>();
        _Seconds_Text = this.gameObject.transform.Find("Time").GetComponent<Text>();
       
        SetRecord(0, "ナナシノさん", 0f);
    }
    public void SetRecord(int rank, string player_Name, float seconds)
    {
        this.rank = rank;
        this.player_Name = player_Name;
        this.seconds = seconds;
        
        SetRank(rank);
        _Player_Name_Text.text = player_Name;
        _Seconds_Text.text = $"{seconds.ToString("F2")}s";
    }
    public void SetRank(int rank)
    {
        this.rank = rank;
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
