using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public sealed class StageManager : MonoBehaviour
{
    [SerializeField] private List<StagePrefab> _stagePrefabs = new List<StagePrefab>();
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _stageOrigin;
    [SerializeField] private UnityEvent _onAllStagesCleared = new UnityEvent();

    private StagePrefab _currentStage;
    private int _stageIndex;
    private bool _advanceRequested;

    private void Start()
    {
        if (_player == null || _stagePrefabs.Count == 0)
        {
            Debug.LogError("Assign a Player and at least one Stage Prefab.", this);
            return;
        }

        for (int index = 0; index < _stagePrefabs.Count; index++)
        {
            StagePrefab stage = _stagePrefabs[index];
            if (stage == null || stage.SpawnPoint == null || stage.Goal == null)
            {
                Debug.LogError($"Stage Prefabs [{index}] needs a prefab, Spawn Point, and Goal.", this);
                return;
            }
        }

        LoadCurrentStage();
    }

    private void Update()
    {
        if (!_advanceRequested)
        {
            return;
        }

        _advanceRequested = false;

        if (_stageIndex == _stagePrefabs.Count - 1)
        {
            _currentStage.Goal.Reached -= RequestAdvance;
            _onAllStagesCleared.Invoke();
            return;
        }

        _currentStage.Goal.Reached -= RequestAdvance;
        _currentStage.gameObject.SetActive(false);
        Destroy(_currentStage.gameObject);

        _stageIndex++;
        LoadCurrentStage();
    }

    private void LoadCurrentStage()
    {
        Transform origin = _stageOrigin != null ? _stageOrigin : transform;
        _currentStage = Instantiate(_stagePrefabs[_stageIndex], origin.position, origin.rotation);

        PlacePlayer(_currentStage.SpawnPoint);
        _currentStage.Goal.Initialize(_player);
        _currentStage.Goal.Reached += RequestAdvance;
    }

    private void RequestAdvance()
    {
        _advanceRequested = true;
    }

    private void PlacePlayer(Transform spawnPoint)
    {
        CharacterController controller = _player.GetComponent<CharacterController>();
        bool restoreController = controller != null && controller.enabled;
        if (restoreController)
        {
            controller.enabled = false;
        }

        if (_player.TryGetComponent(out Rigidbody body))
        {
            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            body.position = spawnPoint.position;
            body.rotation = spawnPoint.rotation;
        }

        _player.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

        if (restoreController)
        {
            controller.enabled = true;
        }
    }
}
