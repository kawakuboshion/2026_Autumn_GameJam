using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// キービジュに付ける：黒から元の色に変わりながら少し縮む
// （透明からフェードすると後ろの背景が見えるので、黒から明るくする）
public class KeyVisualIntro : MonoBehaviour
{
    [SerializeField] private float introTime = 0.8f;

    private void Awake()
    {
        Image image = GetComponent<Image>();
        Color baseColor = image.color;
        Vector3 baseScale = transform.localScale;

        image.color = Color.black;
        transform.localScale = baseScale * 1.08f;

        image.DOColor(baseColor, introTime).SetLink(gameObject);
        transform.DOScale(baseScale, introTime).SetLink(gameObject);
    }
}
