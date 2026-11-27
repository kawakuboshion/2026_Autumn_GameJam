using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GateButton : MonoBehaviour
{
    [SerializeField] public GateType type;
    [SerializeField] private Transform defaultPos;
    [SerializeField] private Transform pressedPos;
    [SerializeField] private float animTime = 0.5f;
    public event Action<GateType> OnPressed = null;

    private void Start()
    {
        OnPressed += PressAnimation;
    }

    private void OnDisable()
    {
        OnPressed -= PressAnimation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            OnPressed?.Invoke(type);
        }
    }

    private void PressAnimation(GateType type)
    {
        if(type == this.type)
        {
            transform.DOMove(pressedPos.position, animTime);
        }
        else
        {
            transform.DOMove(defaultPos.position, animTime);
        }
    }
}
