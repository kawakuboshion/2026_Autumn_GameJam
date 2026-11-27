using System.Collections;
using UnityEngine;

// ボタンの親（CanvasGroup付き）に付ける：演出中はボタンを押せない
public class ButtonLock : MonoBehaviour
{
    [SerializeField] private float lockTime = 1.4f;   // 演出が終わるまでの時間

    private CanvasGroup group;

    private void Start()
    {
        group = GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        StartCoroutine(Unlock());
    }

    private IEnumerator Unlock()
    {
        yield return new WaitForSeconds(lockTime);
        group.blocksRaycasts = true;
    }
}
