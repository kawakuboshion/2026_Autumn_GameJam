using UnityEngine;
using UnityEngine.UI;

public class Record_Object : MonoBehaviour
{
    private int rank;
    private int seconds;
    private string player_Name;
    [SerializeField] private Text rank_Text;
    [SerializeField] private Text seconds_Text;
    [SerializeField] private Text player_Name_Text;


    private void Awake()
    {
        rank_Text = this.gameObject.transform.Find("Rank").GetComponent<Text>();
        player_Name_Text = this.gameObject.transform.Find("Name").GetComponent<Text>();
        seconds_Text = this.gameObject.transform.Find("Time").GetComponent<Text>();
    }
    public void SetRecord(int rank, string player_Name, int seconds)
    {
        this.rank = rank;
        this.player_Name = player_Name;
        this.seconds = seconds;
        
        rank_Text.text = rank.ToString();
        player_Name_Text.text = player_Name;
        seconds_Text.text = seconds.ToString();
    }
    public void SetRank(int rank)
    {
        this.rank = rank;
        rank_Text.text = rank.ToString();
    }
}
