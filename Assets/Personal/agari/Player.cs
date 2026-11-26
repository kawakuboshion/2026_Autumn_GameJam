using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private PlayerInput playerInput;
    private string lastKey = "";

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        Vector2 move = playerInput.actions["Move"].ReadValue<Vector2>(); 
        Vector3 delta = new Vector3(-move.x, 0f, -move.y);
        transform.position += delta * speed * Time.deltaTime;
        string key = GetKeyName(move);
        if (key != lastKey)
        {
            if (key != "")
            {
                Debug.Log(key + " が入力された");
            }
            lastKey = key;
        }
    }

    private string GetKeyName(Vector2 move)
    {
        if (move.y > 0.5f) return "W";
        if (move.y < -0.5f) return "S";
        if (move.x < -0.5f) return "A";
        if (move.x > 0.5f) return "D";
        return "";
    }
}