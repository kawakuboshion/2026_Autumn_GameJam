using UnityEngine;

/// <summary>
/// プレイヤーが歩いているあいだ、足音を繰り返し鳴らす
/// </summary>
public class WalkSE : MonoBehaviour
{
    [SerializeField] private Player player;

    [Tooltip("足音専用のAudioSource")]
    [SerializeField] private AudioSource seSource;

    [Tooltip("歩いているときに繰り返し鳴らす足音")]
    [SerializeField] private AudioClip walkClip;

    private Vector3 lastPosition;

    private void Start()
    {
        seSource.clip = walkClip;
        lastPosition = player.transform.position;
    }

    private void Update()
    {
        Vector3 position = player.transform.position;
        bool isWalking = player.IsPlaying && (position - lastPosition).sqrMagnitude > 0.000001f;
        lastPosition = position;

        // 止まったときはループだけを切り、今流れている分は最後まで鳴らす
        seSource.loop = isWalking;

        if (isWalking && !seSource.isPlaying)
        {
            seSource.Play();
        }
    }
}
