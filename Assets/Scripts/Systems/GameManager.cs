using System;
using UnityEngine;

[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Paused,
        GameOver
    }

    public static GameManager Instance { get; private set; }

    [Header("State")]
    [SerializeField] GameState _state = GameState.Playing;

    [Header("Pause")]
    [SerializeField] bool _enablePauseHotkey = false;
    [SerializeField] KeyCode _pauseKey = KeyCode.Escape;
    [SerializeField] bool _lockCursorOnPlay = true;

    int _kills;
    string _lastDeathCause = "UNEXPECTED CONDITION";
    PlayerStats _playerStats;

    public GameState State => _state;
    public int Kills => _kills;
    public string LastDeathCause => _lastDeathCause;

    public event Action OnGameOver;
    public event Action OnPause;
    public event Action OnResume;
    public event Action<int> OnKillsChanged;
    public event Action<GameState> OnStateChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (_lockCursorOnPlay)
            SetCursorLocked(true);

        _playerStats = FindObjectOfType<PlayerStats>();
        if (_playerStats != null)
            _playerStats.OnDied += HandlePlayerDied;
    }

    void OnEnable()
    {
        EnemyEventEmitter.OnEnemyDied += HandleEnemyDied;
    }

    void OnDisable()
    {
        EnemyEventEmitter.OnEnemyDied -= HandleEnemyDied;

        if (_playerStats != null)
            _playerStats.OnDied -= HandlePlayerDied;

        if (Instance == this)
            Instance = null;
    }

    void Update()
    {
        if (!_enablePauseHotkey)
            return;

        if (Input.GetKeyDown(_pauseKey))
            TogglePause();
    }

    public void TogglePause()
    {
        if (_state == GameState.Playing)
            Pause();
        else if (_state == GameState.Paused)
            Resume();
    }

    public void Pause()
    {
        if (_state != GameState.Playing)
            return;

        SetState(GameState.Paused);
        Time.timeScale = 0f;
        SetCursorLocked(false);
        OnPause?.Invoke();
    }

    public void Resume()
    {
        if (_state != GameState.Paused)
            return;

        Time.timeScale = 1f;
        SetState(GameState.Playing);
        SetCursorLocked(true);
        OnResume?.Invoke();
    }

    public void TriggerGameOver()
    {
        if (_state == GameState.GameOver)
            return;

        Time.timeScale = 0f;
        SetState(GameState.GameOver);
        SetCursorLocked(false);
        OnGameOver?.Invoke();
    }

    public void SetDeathCause(string cause)
    {
        if (string.IsNullOrWhiteSpace(cause))
            return;

        _lastDeathCause = cause;
    }

    void HandleEnemyDied(Enemy enemy)
    {
        _kills = Mathf.Max(0, _kills + 1);
        OnKillsChanged?.Invoke(_kills);
    }

    void HandlePlayerDied()
    {
        TriggerGameOver();
    }

    void SetState(GameState newState)
    {
        if (_state == newState)
            return;

        _state = newState;
        OnStateChanged?.Invoke(_state);
    }

    void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
