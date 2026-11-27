using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ButtonOperatedGate : MonoBehaviour
{
    [SerializeField] public GateType type;
    [SerializeField] private Transform defaultPos;
    [SerializeField] private Transform openedPos;
    [SerializeField] private float animTime = 0.5f;
    private Collider collider;

    void Start()
    {
        collider = GetComponent<Collider>();
        collider.enabled = true;
    }

    public void ChangeDoorState(GateType type)
    {
        if (type == this.type)
        {
            collider.enabled = false;
            transform.DOMove(openedPos.position, animTime);
        }
        else
        {
            collider.enabled = true;
            transform.DOMove(defaultPos.position, animTime);
        }
    }
}
