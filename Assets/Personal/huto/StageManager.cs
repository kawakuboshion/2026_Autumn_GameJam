using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public sealed class StageManager : MonoBehaviour
{
    public int StageIndex => _stageIndex;
    [SerializeField] private List<StagePrefab> _stagePrefabs = new List<StagePrefab>();
    [SerializeField] private Player _player;
    [SerializeField] private Transform _stageOrigin;
    [SerializeField] private UnityEvent _onAllStagesCleared = new UnityEvent();
    [SerializeField] private StartCountdown _startCountDown;
    [SerializeField] private TimeManager _timeManager;

    private StagePrefab _currentStage;
    private int _stageIndex;
    private bool _advanceRequested;
    private bool _isTransitioning;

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
        _startCountDown.Play();
    }

    private void Update()
    {
        if (!_advanceRequested || _isTransitioning)
        {
            return;
        }

        _advanceRequested = false;
        _currentStage.Goal.Reached -= RequestAdvance;

        if (_stageIndex == _stagePrefabs.Count - 1)
        {
            _onAllStagesCleared.Invoke();
            Debug.Log("終わったよ");
            return;
        }

        FadeManager fadeManager = FadeManager.Instance;
        if (fadeManager == null)
        {
            Debug.LogWarning("FadeManager が見つからないため、そのまま次のステージに進みます。", this);
            SwitchToNextStage();
            return;
        }

        _isTransitioning = true;
        _timeManager.Pause();

        fadeManager.FadePanel(isFadeIN: false, onComplate: () =>
        {
            SwitchToNextStage();

            fadeManager.FadePanel(isFadeIN: true, onComplate: () =>
            {
                _isTransitioning = false;
                _timeManager.OnStageCleared();
                _timeManager.Resume();
            });
        });
    }

    private void LoadCurrentStage()
    {
        Transform origin = _stageOrigin != null ? _stageOrigin : transform;
        _currentStage = Instantiate(_stagePrefabs[_stageIndex], origin.position, origin.rotation);

        PlacePlayer(_currentStage.SpawnPoint);
        _currentStage.Goal.Initialize(_player.transform);
        _currentStage.Goal.Reached += RequestAdvance;
    }

    private void RequestAdvance()
    {
        _advanceRequested = true;
    }

    private void SwitchToNextStage()
    {
        _currentStage.gameObject.SetActive(false);
        Destroy(_currentStage.gameObject);

        _stageIndex++;
        LoadCurrentStage();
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

        _player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

        if (restoreController)
        {
            controller.enabled = true;
        }
    }
}
