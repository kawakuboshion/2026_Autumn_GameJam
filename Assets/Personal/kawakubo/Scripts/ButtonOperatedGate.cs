using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ButtonOperatedGate : MonoBehaviour
{
    [SerializeField] public GateType type;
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
        }
        else
        {
            collider.enabled = true;
        }
    }
}
