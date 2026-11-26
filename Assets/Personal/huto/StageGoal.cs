using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class StageGoal : MonoBehaviour
{
    public event Action Reached;

    private Transform _player;
    private bool _reached;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    public void Initialize(Transform player)
    {
        _player = player;
        _reached = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_reached || _player == null)
        {
            return;
        }

        Transform hit = other.transform;
        if (hit != _player && !hit.IsChildOf(_player))
        {
            return;
        }

        _reached = true;
        Reached?.Invoke();
    }
}
