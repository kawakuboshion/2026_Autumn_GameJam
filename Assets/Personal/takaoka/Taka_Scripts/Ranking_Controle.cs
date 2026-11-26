using System.Collections.Generic;
using UnityEngine;

public class Ranking_Controle : MonoBehaviour
{
    [Header("ContentParent")]
    [SerializeField] private GameObject _Parent;
    [Header("Object Pool Settings")]
    [SerializeField] private GameObject _Record_Object_Prefab;
    [SerializeField] private int max_Rank = 10;
    private readonly List<GameObject> record_Objects = new List<GameObject>();

    private void Start()
    {
        for (int i = 0; i < max_Rank; i++)
        {
            GameObject record_Object = Instantiate(_Record_Object_Prefab, _Parent.transform);
            record_Objects.Add(record_Object);
            record_Object.GetComponent<Record_Object>().SetRank(i + 1);
        }
    }
}
