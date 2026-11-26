using UnityEngine;

public sealed class StagePrefab : MonoBehaviour
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private StageGoal _goal;

    public Transform SpawnPoint => _spawnPoint;
    public StageGoal Goal => _goal;
}
