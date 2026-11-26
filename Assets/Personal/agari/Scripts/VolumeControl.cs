using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class VolumeControl : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string paramName = "MyExposedParam";   // ミキサーで公開した名前

    // 5段階の音量（0〜1）。好きな値に変えてOK
    private List<float> volumeList = new List<float> { 0.2f, 0.4f, 0.6f, 0.8f, 1.0f };

    private int level = 4;   // 0〜4

    private void Start()
    {
        level = PlayerPrefs.GetInt("VolumeLevel", 4);
        ApplyVolume();
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }

    // 段階を直接指定する（0〜4）
    public void SetLevel(int newLevel)
    {
        if (newLevel < 0)
        {
            return;
        }
        if (newLevel > 4)
        {
            return;
        }
        level = newLevel;
        ApplyVolume();
    }

    // ＋ボタン用
    public void LevelUp()
    {
        if (level < 4)
        {
            level = level + 1;
            ApplyVolume();
        }
    }

    // −ボタン用
    public void LevelDown()
    {
        if (level > 0)
        {
            level = level - 1;
            ApplyVolume();
        }
    }

    private void ApplyVolume()
    {
        // 0〜1の値をdBに変換してミキサーに渡す
        float volume = volumeList[level];
        float dB = Mathf.Log10(volume) * 20f;
        audioMixer.SetFloat(paramName, dB);

        PlayerPrefs.SetInt("VolumeLevel", level);
    }
}
