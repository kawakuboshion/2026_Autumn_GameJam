using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioClip titleBGM;
    [SerializeField] private AudioClip gameBGM;
    [SerializeField] private AudioClip resultBGM;

    private AudioSource audioSource;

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

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // シーンが読み込まれたら、シーン名に合わせて BGM を切り替える
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TitleScene")
        {
            PlayBGM(titleBGM);
        }
        else if (scene.name == "GameScene")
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
        // 同じ曲が流れているときは最初からやりd直さない
        if (audioSource.clip == clip) return;
        audioSource.clip = clip;
        audioSource.Play();
    }
}