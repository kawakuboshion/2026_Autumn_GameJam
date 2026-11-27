using System.Collections;
using UnityEngine;
using DG;
using DG.Tweening;

public class WarpHole : MonoBehaviour
{
    [SerializeField] private WarpHole destination;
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
            StartCoroutine(Warp(other.gameObject));
            destination.isWarping = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        //ワープの範囲外に出るまでワープさせない
        isWarping = false;
    }

    private IEnumerator Warp(GameObject player)
    {
        isWarping = true;

        //プレイヤーの移動を止める

        //落下地点まで移動させる
        player.transform.DOMove(ImpactPos.position, moveTime);
        yield return new WaitForSeconds(moveTime);

        //落下
        player.transform.DOMove(ImpactPos.position + new Vector3(0, fallDistance, 0), fallTime);
        yield return new WaitForSeconds(fallTime);

        //ワープ
        player.transform.position = destination.ImpactPos.position + new Vector3(0, destination.fallDistance, 0);

        //上昇
        player.transform.DOMove(destination.ImpactPos.position, ascendingTime);
        yield return new WaitForSeconds(ascendingTime);

        isWarping = false;
    }
}
