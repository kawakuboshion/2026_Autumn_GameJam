using System.Collections;
using UnityEngine;

public class LightningWall : MonoBehaviour
{
    [SerializeField] private float stunDuration = 1f;
    [SerializeField] private float knockbackPower = 2f;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player player))
        {
            Vector3 hitPoint = other.ClosestPoint(transform.position);
            Knockback(other.gameObject, hitPoint);
            StartCoroutine(StartStun(player));
        }
    }

    private IEnumerator StartStun(Player player)
    {
        player.IsPlaying = false;
        yield return new WaitForSeconds(stunDuration);
        player.IsPlaying = true;
    }

    private void Knockback(GameObject gameObject, Vector3 hitPoint)
    {
        Vector3 direction = transform.position - hitPoint;
        direction = direction.normalized;
        Vector3 start = gameObject.transform.position;
        if(gameObject.TryGetComponent(out Rigidbody rb))
        {
            rb.linearVelocity = -direction * knockbackPower;
        }
    }
}
