using System;
using UnityEngine;

public class GateButton : MonoBehaviour
{
    [SerializeField] public GateType type;
    public event Action<bool> OnPressed = null;
    public bool canPress = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && canPress)
        {
            OnPressed?.Invoke(true);
        }
    }
}
