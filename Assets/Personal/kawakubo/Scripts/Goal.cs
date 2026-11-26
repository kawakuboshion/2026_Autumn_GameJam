using UnityEngine;
using System;

public class Goal : MonoBehaviour
{
    public static event Action OnGoaled = null;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            OnGoaled?.Invoke();
        }
    }
}
