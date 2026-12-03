using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Unityroom.Client;

public sealed class StageManager : MonoBehaviour
{
    public int StageIndex => _stageIndex;
    [SerializeField] private List<StagePrefab> _stagePrefabs = new List<StagePrefab>();
    [SerializeField] private Player _player;
    [SerializeField] private Transform _stageOrigin;
    [SerializeField] private UnityEvent _onAllStagesCleared = new UnityEvent();
    [SerializeField] private StartCountdown _startCountDown;
    [SerializeField] private TimeManager _timeManager;

    [Header("unityroom Ranking")]
    [SerializeField] private string _unityroomHmacKey;
    [SerializeField, Min(1)] private int _unityroomScoreboardId = 1;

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
            _timeManager.Pause();
            float remainingTime = _timeManager.RemainingTime;
            _onAllStagesCleared.Invoke();
            SubmitClearScore(remainingTime);
            AudioManager.Instance.PlayResultBGM();
            _player.IsPlaying = false;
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
        _player.IsPlaying = false;
        _timeManager.Pause();

        fadeManager.FadePanel(isFadeIN: false, onComplate: () =>
        {
            SwitchToNextStage();

            fadeManager.FadePanel(isFadeIN: true, onComplate: () =>
            {
                _isTransitioning = false;
                _player.IsPlaying = true;
                _timeManager.OnStageCleared();
                _timeManager.Resume();
            });
        });
    }

    private async void SubmitClearScore(float remainingTime)
    {
        if (Application.platform != RuntimePlatform.WebGLPlayer ||
            remainingTime <= 0f || _unityroomScoreboardId < 1 ||
            string.IsNullOrWhiteSpace(_unityroomHmacKey))
        {
            return;
        }

        try
        {
            using var client = new UnityroomClient
            {
                HmacKey = _unityroomHmacKey.Trim()
            };
            await client.Scoreboards.SendAsync(new()
            {
                ScoreboardId = _unityroomScoreboardId,
                Score = remainingTime
            });
        }
        catch (UnityroomApiException exception)
        {
            Debug.LogWarning($"unityroomのスコア送信に失敗しました ({exception.ErrorCode})。", this);
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning($"unityroomのスコア送信に失敗しました ({exception.GetType().Name})。", this);
        }
    }

    private void LoadCurrentStage()
    {
        Transform origin = _stageOrigin != null ? _stageOrigin : transform;
        _currentStage = Instantiate(_stagePrefabs[_stageIndex], origin.position, origin.rotation);
        AudioManager.Instance?.StopDuplicateGameBGM();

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
