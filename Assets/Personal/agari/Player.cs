using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float bounceDistance = 0.3f;

    private PlayerInput playerInput;
    private string lastKey = "";

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        Vector2 move = playerInput.actions["Move"].ReadValue<Vector2>();

        // A で X 増加、D で X 減少、W で Z 減少、S で Z 増加になるよう符号を反転
        Vector3 delta = new Vector3(-move.x, 0f, -move.y);
        transform.position += delta * speed * Time.deltaTime;

        string key = GetKeyName(move);

        // デバッグ用ログ
        if (key != lastKey)
        {
            if (key != "")
            {
                Debug.Log(key + " が入力された");
            }
            lastKey = key;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Wall")) return;

        // 壁からプレイヤーへ向かう法線を取り、床に沈まないよう Y は使わない
        Vector3 normal = collision.contacts[0].normal;
        normal.y = 0f;
        transform.position += normal.normalized * bounceDistance;

        Debug.Log("Wall に衝突して跳ね戻した");
    }

    private string GetKeyName(Vector2 move)
    {
        // 斜め入力では縦方向（W/S）が優先される
        if (move.y > 0.5f) return "W";
        if (move.y < -0.5f) return "S";
        if (move.x < -0.5f) return "A";
        if (move.x > 0.5f) return "D";
        return "";
    }
}