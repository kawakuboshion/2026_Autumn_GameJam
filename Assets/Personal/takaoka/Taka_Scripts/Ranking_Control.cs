using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ranking_Control : MonoBehaviour
{
    [Header("ContentParent")]
    [SerializeField] private GameObject _Parent;
    [Header("Object Pool Settings")]
    [SerializeField] private GameObject _Record_Object_Prefab;
    [SerializeField] private int max_Rank = 10;
    private readonly List<GameObject> record_Objects = new List<GameObject>();
    public float Record_Time { get; private set; }

    private void Start()
    {
        for (int i = 0; i < max_Rank; i++)
        {
            GameObject record_Object = Instantiate(_Record_Object_Prefab, _Parent.transform);
            record_Objects.Add(record_Object);
            record_Object.GetComponent<Record_Object>().SetRank(i + 1);
        }
    }
    //ランキング更新
    public void UpdateRanking(float time, string player_Name)
    {
        foreach (GameObject record_Object in record_Objects)
        {
            Record_Object record = record_Object.GetComponent<Record_Object>();
            if (time > record.Seconds)
            {
                int index = record_Objects.IndexOf(record_Object);
                for (int i = max_Rank - 1; i > index; i--)
                {
                    Record_Object next_Record = record_Objects[i - 1].GetComponent<Record_Object>();
                    //Debug.Log("A");
                    record_Objects[i].GetComponent<Record_Object>().SetRecord(next_Record.Rank + 1, next_Record.Player_Name, next_Record.Seconds);
                }
                //Debug.Log("B");
                record.SetRecord(index + 1, player_Name, time);
                break;
            }
        }
    }
}
