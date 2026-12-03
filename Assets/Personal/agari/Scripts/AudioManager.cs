using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource bgmSource;   // BGM用（Output は BGM グループ）
    [SerializeField] private AudioSource seSource;    // SE用（Output は SE グループ）
    [SerializeField] private AudioClip titleBGM;
    [SerializeField] private AudioClip gameBGM;
    [SerializeField] private AudioClip resultBGM;
    [SerializeField] private AudioClip gameoverClip;

    void Awake()
    {
        // すでにあるときは、あとから来たほうを消して1つだけにする
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource == null)
        {
            Debug.LogWarning("AudioManager: BGM用の AudioSource が設定されていない");
            return;
        }
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;

        SceneManager.sceneLoaded += OnSceneLoaded;

        // 最初のシーンの BGM を鳴らす
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    // シーンが読み込まれたら、シーン名に合わせて BGM を切り替える
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TitleScene")
        {
            PlayBGM(titleBGM);
        }
        else if (scene.name == "InGame")
        {
            PlayBGM(gameBGM);
        }
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    // リザルトを表示するときに呼ぶ
    public void PlayResultBGM()
    {
        PlayBGM(resultBGM);
    }
    public void PlayGameoverBGM()
    {
        PlayBGM(gameoverClip);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null)
        {
            return;
        }
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: 鳴らす BGM が設定されていない");
            return;
        }

        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopDuplicateGameBGM()
    {
        if (bgmSource == null) return;

        foreach (AudioSource source in FindObjectsByType<AudioSource>())
        {
            if (source == bgmSource || source.clip == null) continue;

            if (source.clip == gameBGM ||
                (bgmSource.outputAudioMixerGroup != null &&
                 source.outputAudioMixerGroup == bgmSource.outputAudioMixerGroup))
            {
                source.Stop();
            }
        }
    }

    // ボタンなどのSEを鳴らす
    public void PlaySE(AudioClip clip)
    {
        if (seSource == null)
        {
            Debug.LogWarning("AudioManager: SE用の AudioSource が設定されていない");
            return;
        }
        if (clip == null)
        {
            return;
        }
        seSource.PlayOneShot(clip);
    }
}
