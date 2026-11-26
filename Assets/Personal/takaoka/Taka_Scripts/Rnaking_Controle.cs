using System.Collections.Generic;
using UnityEngine;

public class Rnaking_Controle : MonoBehaviour
{
    [SerializeField] private int max_Rank = 10;
    private readonly Queue<GameObject> record_Objects = new Queue<GameObject>();

    private void Start()
    {
        
    }
}
