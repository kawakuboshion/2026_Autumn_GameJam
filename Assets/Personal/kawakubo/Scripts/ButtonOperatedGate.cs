using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ButtonOperatedGate : MonoBehaviour
{
    [SerializeField] public GateType type;
    private Collider collider;

    void Start()
    {
        collider = GetComponent<Collider>();
    }

    public void ChangeDoorState(bool isOpen)
    {
        if (isOpen)
        {
            collider.isTrigger = true;
        }
        else
        {
            collider.isTrigger = false;
        }
    }
}
