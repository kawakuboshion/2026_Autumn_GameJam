using TMPro;
using UnityEngine;

/// <summary>
/// 今のステージ番号を画面に表示する
/// </summary>
public class StageView : MonoBehaviour
{
    [Tooltip("ステージ番号を持っているStageManager")]
    [SerializeField] private StageManager stageManager;

    [Tooltip("ステージ番号を表示する文字")]
    [SerializeField] private TMP_Text stageText;

    // 最後に表示したステージ番号(変わったときだけ文字を書き換えるため)
    private int shownStageIndex = -1;

    private void Update()
    {
        int stageIndex = stageManager.StageIndex;
        if (stageIndex == shownStageIndex) return;

        shownStageIndex = stageIndex;

        stageText.text = $"{stageIndex + 1}";
    }
}
