using UnityEngine;

public class RotateImage : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 1f;
    void Update()
    {
        transform.Rotate(new Vector3(0, 0, 1) * rotateSpeed * Time.deltaTime);
    }
}
