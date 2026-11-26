using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float radius = 0.5f;
    [SerializeField] private float turnSpeed = 10f;   // 向きを変える速さ（大きいほど速く向く）
    [SerializeField] private float yawOffset = 90f;   // 向きのY軸のずれ（プラス90度）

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
        Vector3 delta = new Vector3(move.x, 0f, move.y);
        Vector3 next = transform.position + delta * speed * Time.deltaTime;

        // 動いた先が壁じゃなければ動く
        if (!IsWall(next))
        {
            transform.position = next;
        }

        // 移動しているときは、移動する方向を向く（止まっているときは向きを変えない）
        if (delta.sqrMagnitude > 0.0001f)
        {
            Quaternion moveRotation = Quaternion.LookRotation(delta);
            Quaternion targetRotation = moveRotation * Quaternion.Euler(0f, yawOffset, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        string key = GetKeyName(move);

        // 毎フレームログが出ないよう、キーが変わったときだけ出す
        if (key != lastKey)
        {
            if (key != "")
            {
                Debug.Log(key + " が入力された");
            }
            lastKey = key;
        }
    }

    private bool IsWall(Vector3 position)
    {
        Collider[] hits = Physics.OverlapSphere(position, radius);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].tag == "Wall")
            {
                return true;
            }
        }
        return false;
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
