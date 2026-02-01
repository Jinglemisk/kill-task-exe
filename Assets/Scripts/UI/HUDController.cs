using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class HUDController : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] TextMeshProUGUI _statsTop;
    [SerializeField] TextMeshProUGUI _statsBottom;

    [Header("Format")]
    [SerializeField] string _topFormat = "HEALTH {0} | WILL {1} | SANITY {2}";
    [SerializeField] string _bottomFormat = "AMMO {0} | ALIVE {1} | KILLS {2}";

    PlayerStats _playerStats;
    EnemySpawner _spawner;
    GameManager _gameManager;

    int _health;
    int _will;
    int _sanity;
    int _ammo;
    int _alive;
    int _kills;

    void Awake()
    {
        if (_playerStats == null)
            _playerStats = FindObjectOfType<PlayerStats>();

        if (_spawner == null)
            _spawner = FindObjectOfType<EnemySpawner>();

        _gameManager = GameManager.Instance != null ? GameManager.Instance : FindObjectOfType<GameManager>();
    }

    void OnEnable()
    {
        if (_playerStats != null)
        {
            _playerStats.OnHealthChanged += HandleHealthChanged;
            _playerStats.OnWillChanged += HandleWillChanged;
            _playerStats.OnSanityChanged += HandleSanityChanged;
            _playerStats.OnAmmoChanged += HandleAmmoChanged;

            _health = _playerStats.Health;
            _will = _playerStats.Will;
            _sanity = _playerStats.Sanity;
            _ammo = _playerStats.Ammo;
        }

        if (_spawner != null)
            _spawner.OnAliveCountChanged += HandleAliveChanged;

        if (_gameManager != null)
        {
            _kills = _gameManager.Kills;
            _gameManager.OnKillsChanged += HandleKillsChanged;
        }

        RefreshAll();
    }

    void OnDisable()
    {
        if (_playerStats != null)
        {
            _playerStats.OnHealthChanged -= HandleHealthChanged;
            _playerStats.OnWillChanged -= HandleWillChanged;
            _playerStats.OnSanityChanged -= HandleSanityChanged;
            _playerStats.OnAmmoChanged -= HandleAmmoChanged;
        }

        if (_spawner != null)
            _spawner.OnAliveCountChanged -= HandleAliveChanged;

        if (_gameManager != null)
            _gameManager.OnKillsChanged -= HandleKillsChanged;
    }

    void HandleHealthChanged(int current, int max)
    {
        _health = current;
        RefreshTop();
    }

    void HandleWillChanged(int current, int max)
    {
        _will = current;
        RefreshTop();
    }

    void HandleSanityChanged(int current, int max)
    {
        _sanity = current;
        RefreshTop();
    }

    void HandleAmmoChanged(int current, int max)
    {
        _ammo = current;
        RefreshBottom();
    }

    void HandleAliveChanged(int alive)
    {
        _alive = alive;
        RefreshBottom();
    }

    void HandleKillsChanged(int kills)
    {
        _kills = kills;
        RefreshBottom();
    }

    void RefreshAll()
    {
        RefreshTop();
        RefreshBottom();
    }

    void RefreshTop()
    {
        if (_statsTop == null)
            return;

        _statsTop.text = string.Format(_topFormat, _health, _will, _sanity);
    }

    void RefreshBottom()
    {
        if (_statsBottom == null)
            return;

        _statsBottom.text = string.Format(_bottomFormat, _ammo, _alive, _kills);
    }
}
