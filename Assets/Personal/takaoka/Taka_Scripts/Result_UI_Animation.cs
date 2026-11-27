using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class Result_UI_Animation : MonoBehaviour
{
    [Header("UI Animation Settings")]
    [SerializeField] private Image _Congratulation_Image;
    [SerializeField] private float _C_Image_First_Size = 3.0f;
    [SerializeField] private float _First_Animation_Duration = 0.5f;
    [SerializeField] private float _C_Image_Second_Size = 1.0f;
    [SerializeField] private Vector3 movePosition = new Vector3(0, 450, 0);
    [SerializeField] private float _C_Image_Move_Third_Size = 0.5f;
    [SerializeField] private float _Move_Animation_Duration = 1.0f;
    [Header("Back")]
    [SerializeField] private Image _Back_Image;
    [SerializeField] private Color _Back_Image_Color = new Color(145, 145, 145, 1f);
    [SerializeField] private float _Back_Animation_Duration = 1.0f;
    [Header("Result")]
    [SerializeField] private GameObject _Result_Back;
    [SerializeField] private Image _Result_UI;
    [SerializeField] private GameObject _Result_Scripts;
    [SerializeField] private float _Result_Animation_Duration = 1.0f;
    [Header("")]
    private Tween _Congratulation_DO;
    private void Animation()
    {
        _Congratulation_Image.transform.localScale = Vector3.one * _C_Image_First_Size;
        _Congratulation_Image.rectTransform.anchoredPosition = Vector3.zero;
        _Back_Image.color = Color.white;
        _Result_UI.gameObject.SetActive(false);
        _Result_Scripts.SetActive(false);
        _Congratulation_Image.gameObject.SetActive(true);

        _Congratulation_DO = DOTween.Sequence()
            .AppendInterval(0.1f)
            .Append(_Congratulation_Image.rectTransform.DOScale(Vector3.one * _C_Image_Second_Size, _First_Animation_Duration).SetEase(Ease.InOutQuad))
            .Join(_Congratulation_Image.rectTransform.DOShakeAnchorPos(1.0f, new Vector3(50f, 50f, 0f), 10, 90f, false, true).SetEase(Ease.InOutSine)).SetDelay(0.25f)
            .JoinCallback(() =>
            {
                //SEジングル
            })
            .AppendInterval(0.5f)
            .Append(_Congratulation_Image.rectTransform.DOAnchorPos(movePosition, _Move_Animation_Duration).SetEase(Ease.InOutSine))
            .Join(_Congratulation_Image.rectTransform.DOScale(Vector3.one * _C_Image_Move_Third_Size, _Move_Animation_Duration).SetEase(Ease.InOutSine))
            .Join(_Back_Image.DOColor(_Back_Image_Color, _Back_Animation_Duration).SetEase(Ease.InOutSine))
            .AppendInterval(0.2f)
            .AppendCallback(() =>
            {
                _Result_UI.gameObject.SetActive(true);
                _Result_UI.rectTransform.localScale = Vector3.zero;
                _Result_Scripts.SetActive(true);
            })
            .Join(_Result_UI.rectTransform.DOScale(Vector3.one, _Result_Animation_Duration).SetEase(Ease.InOutSine))
            .Play();
    }
    public void RestartAnimation()
    {
        _Result_Back.SetActive(true);
        _Congratulation_DO.Kill();
        Animation();
    }
}
