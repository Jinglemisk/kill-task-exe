using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class BlinkCursor : MonoBehaviour
{
    [SerializeField] Graphic _graphic;
    [SerializeField] float _blinkInterval = 0.5f;

    float _nextToggleTime;

    void Awake()
    {
        if (_graphic == null)
            _graphic = GetComponent<Graphic>();
    }

    void OnEnable()
    {
        _nextToggleTime = Time.unscaledTime + _blinkInterval;
        if (_graphic != null)
            _graphic.enabled = true;
    }

    void Update()
    {
        if (_graphic == null || _blinkInterval <= 0f)
            return;

        if (Time.unscaledTime >= _nextToggleTime)
        {
            _graphic.enabled = !_graphic.enabled;
            _nextToggleTime = Time.unscaledTime + _blinkInterval;
        }
    }
}
