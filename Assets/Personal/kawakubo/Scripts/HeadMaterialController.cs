using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MaterialType
{
    Normal,
    Shining
}
public class HeadMaterialController : MonoBehaviour
{
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material shiningMaterial;
    [SerializeField] private float intervalTime = 0.5f;
    [SerializeField] private MaterialType type = MaterialType.Normal;

    private Renderer renderer;
    private Coroutine flashing;

    private void Start()
    {
        renderer = GetComponent<Renderer>();
        ChangeMaterial(type);
        StartFlashing();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard.aKey.wasPressedThisFrame)
        {
            StopFlashing();
        }
    }

    public void ChangeMaterial(MaterialType type)
    {
        this.type = type;
        renderer.material = type == MaterialType.Normal ? normalMaterial : shiningMaterial;
    }

    public void StartFlashing()
    {
        if (flashing != null) return;

        flashing = StartCoroutine(Flashing());
    }

    public void StopFlashing()
    {
        if (flashing != null)
        {
            StopCoroutine(flashing);
            flashing = null;
        }
    }

    private IEnumerator Flashing()
    {
        yield return null;
        while (true)
        {
            ChangeMaterial(this.type == MaterialType.Normal ? MaterialType.Shining : MaterialType.Normal);
            yield return new WaitForSeconds(intervalTime);
        }
    }
}
