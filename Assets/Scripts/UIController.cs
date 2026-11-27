using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UIController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_InputField studentCodeInput;
    [SerializeField] private TextMeshProUGUI startStatus;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private TextMeshProUGUI orderText;
    [SerializeField] private TextMeshProUGUI answerText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI hudText;
    [SerializeField] private Slider patienceSlider;
    [SerializeField] private GameObject debugPanel;
    [SerializeField] private TextMeshProUGUI debugText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Image clientSquare;

    public string StudentCode
    {
        get
        {
            if (studentCodeInput == null)
                studentCodeInput = FindSceneObject("StudentCode")?.GetComponent<TMP_InputField>();
            return studentCodeInput != null ? studentCodeInput.text.Trim() : "";
        }
    }

    public void ShowStartPanel(bool visible)
    {
        if (startPanel == null) startPanel = FindSceneObject("StartPanel");
        if (startPanel != null) startPanel.SetActive(visible);
    }

    public void ShowGame(bool visible)
    {
        if (gamePanel == null) gamePanel = FindSceneObject("GamePanel");
        if (gamePanel != null)
        {
            gamePanel.SetActive(visible);

            if (visible)
            {
                GameObject pedido = FindSceneObject("PedidoArea");
                GameObject teclado = FindSceneObject("TecladoArea");
                if (pedido != null) pedido.SetActive(true);
                if (teclado != null) teclado.SetActive(true);
            }
        }
        else
        {
            Debug.LogError("No se encontró GamePanel al cambiar de pantalla.");
        }
    }

    public void ShowDebug(bool visible) { if (debugPanel != null) debugPanel.SetActive(visible); }
    public void ToggleDebug() { if (debugPanel != null) debugPanel.SetActive(!debugPanel.activeSelf); }

    public void SetStartStatus(string value) { if (startStatus != null) startStatus.text = value; }
    public void SetOrderText(string value) { if (orderText != null) orderText.text = value; }
    public void SetAnswer(string value)
    {
        if (answerText == null)
        {
            foreach (TextMeshProUGUI candidate in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
                if (candidate != null && candidate.name == "Answer")
                {
                    answerText = candidate;
                    break;
                }
        }

        if (answerText != null)
        {
            answerText.gameObject.SetActive(true);
            answerText.text = string.IsNullOrEmpty(value) ? "S/" : "S/" + value;
            answerText.ForceMeshUpdate();
        }
    }
    public void SetStatus(string value) { if (statusText != null) statusText.text = value; }
    public void SetPatience(float normalized) { if (patienceSlider != null) patienceSlider.value = Mathf.Clamp01(normalized); }
    public void SetDebugText(string value) { if (debugText != null) debugText.text = value; }
    public void SetRemainingTimeReference(TextMeshProUGUI text)
    {
        timeText = text;
    }

    public void SetRemainingTime(float seconds)
    {
        if (timeText != null) timeText.text = Mathf.CeilToInt(Mathf.Max(0f, seconds)).ToString("00") + " s";
    }

    public void SetHud(int level, int coins, int windowCorrect, int windowCount)
    {
        if (hudText != null) hudText.text = "Nivel: " + level + "  |  Monedas: " + coins + "  |  Aciertos ventana: " + windowCorrect + "/" + windowCount;
    }

    public void OnStartClicked()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.StartSession();
        else Debug.LogError("No se encontró GameManager al iniciar.");
    }

    public void OnTerminateClicked()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.TerminateSession();
    }

    public void OnDigitClicked(string digit)
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.AppendDigit(digit);
        else Debug.LogError("No se encontró GameManager para el teclado.");
    }

    public void OnBackspaceClicked()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.Backspace();
    }

    public void OnSubmitClicked()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.SubmitAnswer();
    }

    public void TestAnswerDisplay()
    {
        SetAnswer("123.45");
        Debug.Log("Prueba visual de respuesta: " + (answerText != null ? answerText.text : "answerText nulo"));
    }

    private void Awake()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (studentCodeInput == null) studentCodeInput = FindSceneObject("StudentCode")?.GetComponent<TMP_InputField>();
        if (startPanel == null) startPanel = FindSceneObject("StartPanel");
        if (gamePanel == null) gamePanel = FindSceneObject("GamePanel");
        if (startStatus == null) startStatus = FindSceneObject("StartStatus")?.GetComponent<TextMeshProUGUI>();
        if (answerText == null) answerText = FindSceneObject("Answer")?.GetComponent<TextMeshProUGUI>();
        if (orderText == null) orderText = FindSceneObject("OrderText")?.GetComponent<TextMeshProUGUI>();
        if (statusText == null) statusText = FindSceneObject("Status")?.GetComponent<TextMeshProUGUI>();
        if (hudText == null) hudText = FindSceneObject("HUDText")?.GetComponent<TextMeshProUGUI>();
        if (patienceSlider == null) patienceSlider = FindSceneObject("PatienceBackground")?.GetComponent<Slider>();
        if (debugPanel == null) debugPanel = FindSceneObject("DebugPanel");
        if (debugText == null) debugText = FindSceneObject("DebugText")?.GetComponent<TextMeshProUGUI>();
        if (timeText == null) timeText = FindSceneObject("TimeText")?.GetComponent<TextMeshProUGUI>();
        if (clientSquare == null) clientSquare = FindSceneObject("Cliente")?.GetComponent<Image>();
    }

    private static GameObject FindSceneObject(string objectName)
    {
        foreach (Transform candidate in Resources.FindObjectsOfTypeAll<Transform>())
            if (candidate != null && candidate.name == objectName && candidate.gameObject.scene.isLoaded)
                return candidate.gameObject;
        return null;
    }

    private void Start()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        BindStartButton();
        BindKeypad();

        foreach (TextMeshProUGUI candidate in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
            if (candidate.name == "Answer")
            {
                answerText = candidate;
                candidate.gameObject.SetActive(true);
                candidate.text = "S/";
                break;
            }
    }

    private void BindStartButton()
    {
        GameObject startButtonObject = GameObject.Find("StartButton");
        if (startButtonObject == null) return;
        Button startButton = startButtonObject.GetComponent<Button>();
        if (startButton == null) return;
        startButton.onClick.RemoveAllListeners();
        startButton.onClick.AddListener(OnStartClicked);
    }

    private void BindKeypad()
    {
        for (int digit = 0; digit <= 9; digit++)
        {
            GameObject buttonObject = GameObject.Find("Digit" + digit);
            if (buttonObject == null) continue;
            Button button = buttonObject.GetComponent<Button>();
            if (button == null) continue;
            int digitValue = digit;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => OnDigitClicked(digitValue.ToString()));
        }

        BindNamedButton("DotButton", () => OnDigitClicked("."));
        BindNamedButton("BackButton", OnBackspaceClicked);
        BindNamedButton("SubmitButton", OnSubmitClicked);
        BindNamedButton("TerminateButton", OnTerminateClicked);
    }

    private void BindNamedButton(string objectName, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = GameObject.Find(objectName);
        if (buttonObject == null) return;
        Button button = buttonObject.GetComponent<Button>();
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    public void Configure(GameManager manager, TMP_InputField codeInput, TextMeshProUGUI startStatusText,
        GameObject start, GameObject game, TextMeshProUGUI order, TextMeshProUGUI answer,
        TextMeshProUGUI status, TextMeshProUGUI hud, Slider patience, GameObject debug,
        TextMeshProUGUI debugInfo, Image square)
    {
        gameManager = manager;
        studentCodeInput = codeInput;
        startStatus = startStatusText;
        startPanel = start;
        gamePanel = game;
        orderText = order;
        answerText = answer;
        statusText = status;
        hudText = hud;
        patienceSlider = patience;
        debugPanel = debug;
        debugText = debugInfo;
        clientSquare = square;

        BindKeypad();
        foreach (TextMeshProUGUI candidate in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
            if (candidate.name == "Answer")
            {
                answerText = candidate;
                candidate.gameObject.SetActive(true);
                candidate.text = "S/";
                break;
            }
    }

    public void RebindAllControls()
    {
        BindStartButton();
        BindKeypad();
        EnsureAnswerReference();
    }

    public void EnsureAnswerReference()
    {
        foreach (TextMeshProUGUI candidate in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
            if (candidate != null && candidate.name == "Answer")
            {
                answerText = candidate;
                candidate.gameObject.SetActive(true);
                candidate.text = string.IsNullOrEmpty(candidate.text) ? "S/" : candidate.text;
                break;
            }
    }

    private void Update()
    {
        if (clientSquare != null && gameManager != null)
            clientSquare.color = Color.HSVToRGB((gameManager.Level * 0.13f) % 1f, 0.75f, 0.85f);

        CheckDirectStartClick();
    }

    private void CheckDirectStartClick()
    {
        if (startPanel == null || !startPanel.activeInHierarchy) return;

        GameObject startButtonObject = FindSceneObject("StartButton");
        if (startButtonObject == null) return;

        RectTransform rect = startButtonObject.GetComponent<RectTransform>();
        Button button = startButtonObject.GetComponent<Button>();
        if (rect == null || button == null || !button.interactable) return;

        if (UnityEngine.InputSystem.Mouse.current == null) return;

        Vector2 screenPosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        bool pressed = UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame;

        if (pressed && RectTransformUtility.RectangleContainsScreenPoint(rect, screenPosition, null))
            OnStartClicked();
    }
}
