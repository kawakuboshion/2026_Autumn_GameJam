using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class WarpHole : MonoBehaviour
{
    [SerializeField] public WarpHole destination;
    [SerializeField] private Image image;
    [SerializeField] private ParticleSystem effect;
    [SerializeField, Tooltip("プレイヤーが落下する場所")] private Transform ImpactPos;
    [SerializeField] private float fallDistance;

    [Header("Animation")]
    [SerializeField] private float moveTime = 0.2f;
    [SerializeField] private float fallTime = 0.2f;
    [SerializeField] private float ascendingTime = 0.2f;
    public bool isWarping = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        if(!isWarping && !destination.isWarping)
        {
            isWarping = true;
            destination.isWarping = true;

            image.color = Color.black;
            destination.image.color = Color.black;

            effect.Stop();

            StartCoroutine(Warp(other.gameObject));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        //ワープの範囲外に出るまでワープさせない
        isWarping = false;
        destination.isWarping = false;

        image.color = Color.white;
        destination.image.color = Color.white;

        effect.Play();
    }

    private IEnumerator Warp(GameObject player)
    {
        //落下地点まで移動させる
        player.transform.DOMove(ImpactPos.position, moveTime);
        yield return new WaitForSeconds(moveTime);

        //落下
        player.transform.DOMove(ImpactPos.position + new Vector3(0, fallDistance, 0), fallTime);
        yield return new WaitForSeconds(fallTime);

        //ワープ
        player.transform.position = destination.ImpactPos.position + new Vector3(0, destination.fallDistance, 0);
        isWarping = true;
        destination.isWarping = true;

        //上昇
        player.transform.DOMove(destination.ImpactPos.position, ascendingTime);
        yield return new WaitForSeconds(ascendingTime);
    }
}
