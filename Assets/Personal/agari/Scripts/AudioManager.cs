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
        else if (scene.name == "agari")
        {
            PlayBGM(gameBGM);
        }
    }

    // リザルトを表示するときに呼ぶ
    public void PlayResultBGM()
    {
        PlayBGM(resultBGM);
    }

    public void PlayBGM(AudioClip clip)
    {
<<<<<<< HEAD
        if (bgmSource == null)
        {
            return;
        }
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: 鳴らす BGM が設定されていない");
            return;
        }

=======
        if (clip == null) return; 
>>>>>>> ce30dfae9283a945214c1238c53ffce78836c395
        // 同じ曲が流れているときは最初からやり直さない
        if (bgmSource.clip == clip) return;
        bgmSource.clip = clip;
        bgmSource.Play();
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
