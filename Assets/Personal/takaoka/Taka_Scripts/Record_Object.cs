using UnityEngine;
using UnityEngine.UI;

public class Record_Object : MonoBehaviour
{
    private int rank;
    private int seconds;
    private string player_Name;
    [SerializeField] private Text _Rank_Text;
    [SerializeField] private Text _Seconds_Text;
    [SerializeField] private Text _Player_Name_Text;

    private void Awake()
    {
        _Rank_Text = this.gameObject.transform.Find("Rank").GetComponent<Text>();
        _Player_Name_Text = this.gameObject.transform.Find("Name").GetComponent<Text>();
        _Seconds_Text = this.gameObject.transform.Find("Time").GetComponent<Text>();
    }
    public void SetRecord(int rank, string player_Name, int seconds)
    {
        this.rank = rank;
        this.player_Name = player_Name;
        this.seconds = seconds;
        
        _Rank_Text.text = rank.ToString();
        _Player_Name_Text.text = player_Name;
        _Seconds_Text.text = seconds.ToString();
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
