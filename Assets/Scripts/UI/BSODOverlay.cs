using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class BSODOverlay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject _root;
    [SerializeField] TextMeshProUGUI _text;
    [SerializeField] TextMeshProUGUI _restartText;
    [SerializeField] RectTransform _cursorRect;

    [Header("Text")]
    [TextArea(6, 20)]
    [SerializeField] string _template =
        "A fatal exception has occurred and EL PROJECTO has been shut down to prevent damage to your workstation.\n\n" +
        "{CAUSE}\n\n" +
        "If this is the first time you've seen this screen, try collecting yourself. " +
        "If this screen appears again, follow these steps:\n\n" +
        "- Check to make sure any new equipment is properly installed.\n" +
        "- If this is a new installation, ask your supervisor for any updates you might need.\n\n" +
        "Technical Information:\n\n" +
        "*** STOP: 0x0B00MER (0x00000000, 0x00000000, 0x00000000, 0x00000000)";
    [SerializeField] string _defaultCause = "UNEXPECTED CONDITION";

    [Header("Restart Input")]
    [SerializeField] bool _allowRestart = true;
    [SerializeField] string _restartPrefix = "restart? ";
    [SerializeField] string _restartAnswer = "yes";
    [SerializeField] int _maxInputLength = 8;
    [SerializeField] float _cursorPadding = 6f;
    [SerializeField] Vector2 _restartAnchorPosition = new Vector2(40f, -520f);
    [SerializeField] Vector2 _restartSize = new Vector2(600f, 40f);
    [SerializeField] Vector2 _cursorSize = new Vector2(18f, 28f);
    [SerializeField] int _restartFontSize = 28;
    [SerializeField] float _restartBelowPadding = 24f;

    GameManager _gameManager;
    string _currentInput = string.Empty;
    Keyboard _keyboard;
    bool _textInputRegistered;

    void Awake()
    {
        if (_root != null)
            _root.SetActive(false);
    }

    void OnEnable()
    {
        _gameManager = GameManager.Instance != null ? GameManager.Instance : FindObjectOfType<GameManager>();
        if (_gameManager != null)
            _gameManager.OnGameOver += HandleGameOver;

        TryRegisterKeyboard();
    }

    void OnDisable()
    {
        if (_gameManager != null)
            _gameManager.OnGameOver -= HandleGameOver;

        UnregisterKeyboard();
    }

    void HandleGameOver()
    {
        string cause = _gameManager != null ? _gameManager.LastDeathCause : null;
        Show(cause);
    }

    public void Show(string cause)
    {
        if (_root != null)
            _root.SetActive(true);

        EnsureReferences();

        if (_text == null)
            return;

        string safeCause = string.IsNullOrWhiteSpace(cause) ? _defaultCause : cause;
        _text.text = _template.Replace("{CAUSE}", safeCause);

        _currentInput = string.Empty;
        RefreshRestartPrompt();
    }

    public void Hide()
    {
        if (_root != null)
            _root.SetActive(false);
    }

    void Update()
    {
        if (!_allowRestart || _root == null || !_root.activeSelf)
            return;

        if (_keyboard == null)
            TryRegisterKeyboard();

        if (_keyboard == null)
            return;

        if (_keyboard.backspaceKey.wasPressedThisFrame)
        {
            if (_currentInput.Length > 0)
                _currentInput = _currentInput.Substring(0, _currentInput.Length - 1);
        }

        if (_keyboard.enterKey.wasPressedThisFrame || _keyboard.numpadEnterKey.wasPressedThisFrame)
            TrySubmit();

        RefreshRestartPrompt();
    }

    void TrySubmit()
    {
        if (string.IsNullOrEmpty(_restartAnswer))
            return;

        if (string.Equals(_currentInput.Trim(), _restartAnswer, StringComparison.OrdinalIgnoreCase))
            RestartScene();
    }

    void RefreshRestartPrompt()
    {
        if (_restartText == null)
            return;

        _restartText.text = $"{_restartPrefix}{_currentInput}";
        if (_text != null)
        {
            _text.ForceMeshUpdate();
            _restartText.ForceMeshUpdate();

            RectTransform bsodRect = _text.rectTransform;
            RectTransform restartRect = _restartText.rectTransform;

            restartRect.anchorMin = new Vector2(0f, 1f);
            restartRect.anchorMax = new Vector2(0f, 1f);
            restartRect.pivot = new Vector2(0f, 1f);
            restartRect.sizeDelta = _restartSize;

            float y = bsodRect.anchoredPosition.y - _text.preferredHeight - _restartBelowPadding;
            restartRect.anchoredPosition = new Vector2(bsodRect.anchoredPosition.x, y);
        }

        if (_cursorRect == null)
            return;

        float width = _restartText.preferredWidth;
        Vector2 basePos = _restartText.rectTransform.anchoredPosition;
        _cursorRect.anchoredPosition = new Vector2(basePos.x + width + _cursorPadding, basePos.y);
    }

    void RestartScene()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.Scene current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        UnityEngine.SceneManagement.SceneManager.LoadScene(current.buildIndex);
    }

    void HandleTextInput(char c)
    {
        if (!_allowRestart || _root == null || !_root.activeSelf)
            return;

        if (char.IsControl(c))
            return;

        if (_currentInput.Length < _maxInputLength)
            _currentInput += c;

        RefreshRestartPrompt();
    }

    void TryRegisterKeyboard()
    {
        if (_textInputRegistered)
            return;

        _keyboard = Keyboard.current;
        if (_keyboard == null)
            return;

        _keyboard.onTextInput += HandleTextInput;
        _textInputRegistered = true;
    }

    void UnregisterKeyboard()
    {
        if (!_textInputRegistered)
            return;

        if (_keyboard != null)
            _keyboard.onTextInput -= HandleTextInput;

        _textInputRegistered = false;
        _keyboard = null;
    }

    void EnsureReferences()
    {
        if (_root == null)
            return;

        if (_text == null)
            _text = _root.GetComponentInChildren<TextMeshProUGUI>(true);

        if (_restartText == null)
            _restartText = FindTextByName("BSODRestart");

        if (_cursorRect == null)
            _cursorRect = FindRectByName("BSODCursor");

        if (_restartText == null)
            CreateRestartPrompt();

        if (_cursorRect == null)
            CreateCursor();
    }

    TextMeshProUGUI FindTextByName(string name)
    {
        TextMeshProUGUI[] texts = _root.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i].name == name)
                return texts[i];
        }

        return null;
    }

    RectTransform FindRectByName(string name)
    {
        RectTransform[] rects = _root.GetComponentsInChildren<RectTransform>(true);
        for (int i = 0; i < rects.Length; i++)
        {
            if (rects[i].name == name)
                return rects[i];
        }

        return null;
    }

    void CreateRestartPrompt()
    {
        if (_root == null)
            return;

        GameObject prompt = new GameObject("BSODRestart", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        prompt.transform.SetParent(_root.transform, false);

        TextMeshProUGUI tmp = prompt.GetComponent<TextMeshProUGUI>();
        tmp.text = "restart?";
        tmp.raycastTarget = false;
        tmp.color = Color.white;
        tmp.fontSize = _restartFontSize;
        if (_text != null && _text.font != null)
            tmp.font = _text.font;

        RectTransform rect = tmp.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = _restartAnchorPosition;
        rect.sizeDelta = _restartSize;

        _restartText = tmp;
    }

    void CreateCursor()
    {
        if (_root == null)
            return;

        GameObject cursor = new GameObject("BSODCursor", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image), typeof(BlinkCursor));
        cursor.transform.SetParent(_root.transform, false);

        RectTransform rect = cursor.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(_restartAnchorPosition.x + 160f, _restartAnchorPosition.y);
        rect.sizeDelta = _cursorSize;

        UnityEngine.UI.Image image = cursor.GetComponent<UnityEngine.UI.Image>();
        image.color = Color.white;
        image.raycastTarget = false;

        BlinkCursor blink = cursor.GetComponent<BlinkCursor>();
        blink.enabled = true;

        _cursorRect = rect;
    }
}
