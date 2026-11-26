using System;
using UnityEngine;

public class GateButton : MonoBehaviour
{
    [SerializeField] public GateType type;
    public event Action<GateType> OnPressed = null;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            OnPressed?.Invoke(type);
        }
    }
}
