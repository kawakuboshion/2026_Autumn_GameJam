using UnityEngine;

/// <summary>
/// ステージをクリアしたときに効果音を鳴らす
/// </summary>
public class clearSE : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private AudioSource seSource;

    [Tooltip("鳴らす効果音")]
    [SerializeField] private AudioClip clearClip;
    private int lastStageIndex;

    private void Start()
    {
        lastStageIndex = stageManager.StageIndex;
    }

    private void Update()
    {
        int stageIndex = stageManager.StageIndex;
        if (stageIndex == lastStageIndex) return;

        lastStageIndex = stageIndex;
        Play();
    }

    /// <summary>
    /// クリアの効果音を鳴らす
    /// </summary>
    public void Play()
    {
        seSource.PlayOneShot(clearClip);
    }
}
