using UnityEngine;

public class WarningLight : MonoBehaviour
{
    [SerializeField] private Transform center;
    [SerializeField] private float rotateSpeed;

    void Update()
    {
        transform.RotateAround(center.position, Vector3.up, rotateSpeed * Time.deltaTime);
    }
}
