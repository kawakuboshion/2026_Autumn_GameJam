using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string paramName = "BGMVolume";   // ミキサーで公開した名前
    [SerializeField] private string saveKey = "BGMVolume";     // 保存する名前（BGMとSEで分ける）
    [SerializeField] private Image levelImage;                 // バッテリーの画像
    [SerializeField] private List<Sprite> levelSprites = new List<Sprite> { };   // 消音, 1, 2, 3, 4, 5 の順

    // 6段階の音量。0 / 20 / 40 / 60 / 80 / 100 %
    private List<float> volumeList = new List<float> { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1.0f };

    private int level = 5;   // 0〜5

    private void Start()
    {
        level = PlayerPrefs.GetInt(saveKey, 5);
        ApplyVolume();
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }

    // 段階を指定する（0〜5）。VolumeButton から呼ばれる
    public void SetLevel(int newLevel)
    {
        if (newLevel < 0)
        {
            return;
        }
        if (newLevel > 5)
        {
            return;
        }

        // 20%のときにもう一度1を押したら消音
        if (newLevel == 1 && level == 1)
        {
            newLevel = 0;
        }

        level = newLevel;
        ApplyVolume();
    }

    private void ApplyVolume()
    {
        float volume = volumeList[level];
        float dB = -80f;   // 0%は無音
        if (volume > 0f)
        {
            dB = Mathf.Log10(volume) * 20f;
        }
        audioMixer.SetFloat(paramName, dB);

        // 画像を今の段階に合わせる
        if (levelImage != null && level < levelSprites.Count)
        {
            levelImage.sprite = levelSprites[level];
        }

        PlayerPrefs.SetInt(saveKey, level);
    }
}
