using UnityEngine;

/// <summary>
/// プレイヤーが歩いているあいだ、足音を繰り返し鳴らす
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class WalkSE : MonoBehaviour
{
    [SerializeField] private Player player;

    [Tooltip("歩いているときに繰り返し鳴らす足音")]
    [SerializeField] private AudioClip walkClip;

    // 足音専用のAudioSource(止めたり流したりするので、AudioManagerのものとは分けて、このオブジェクトにつける)
    private AudioSource seSource;
    private Vector3 lastPosition;

    private void Start()
    {
        seSource = GetComponent<AudioSource>();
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
