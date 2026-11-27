using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class GameManager : MonoBehaviour
{
    [SerializeField] private UIController ui;

    private readonly HeuristicRules heuristics = new HeuristicRules();
    private readonly OrderGenerator generator = new OrderGenerator();
    private readonly SessionLogger logger = new SessionLogger();

    private GeneratedOrder currentOrder;
    private int level = 1;
    private int coins;
    private int attempts;
    private float timeLimit;
    private float elapsed;
    private bool activeOrder;
    private bool sessionActive;
    private string answerText = "";
    private string lastRule = "R3";
    private AdaptiveDecision lastDecision;

    public int Level => level;
    public int Coins => coins;

    private void Start()
    {
        if (ui == null) ui = FindFirstObjectByType<UIController>();
        if (ui == null)
        {
            Debug.LogError("UIController no está asignado en la escena.");
            return;
        }

        ui.ShowStartPanel(true);
        ui.ShowDebug(false);
        ui.ShowGame(false);
        ui.SetDebugText("No hay una sesión activa");
    }

    private void Update()
    {
        if (ui == null) ui = FindFirstObjectByType<UIController>();
        if (ui == null) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.f1Key.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame))
            ui.ToggleDebug();

        if (!activeOrder || !sessionActive) return;

        elapsed += Time.deltaTime;
        float remaining = Mathf.Max(0f, timeLimit - elapsed);
        ui.SetPatience(remaining / timeLimit);
        ui.SetRemainingTime(remaining);

        if (remaining <= 0f) CompleteOrder(false, true);
    }

    public void StartSession()
    {
        if (ui == null) ui = FindFirstObjectByType<UIController>();
        if (ui == null)
        {
            Debug.LogError("UIController no disponible al iniciar sesión.");
            return;
        }

        string code = ui.StudentCode;
        if (string.IsNullOrWhiteSpace(code))
        {
            ui.SetStartStatus("Ingresa un código de estudiante.");
            return;
        }

        logger.StartSession(code);
        level = 1;
        coins = 0;
        heuristics.Reset();
        sessionActive = true;
        answerText = "";
        ui.ShowStartPanel(false);
        ui.ShowDebug(false);
        ui.ShowGame(true);
        ui.RebindAllControls();
        ui.SetStartStatus("");
        GenerateNextOrder();
        ui.SetStatus("Sesión iniciada. Resuelve el pedido.");
    }

    public void TerminateSession()
    {
        if (!sessionActive) return;
        activeOrder = false;
        sessionActive = false;
        logger.Close();
        ui.ShowGame(false);
        ui.ShowStartPanel(true);
        ui.SetStartStatus("Archivo cerrado:\n" + logger.FilePath);
    }

    public void AppendDigit(string digit)
    {
        if (!activeOrder) return;
        if (digit == ".")
        {
            if (!answerText.Contains(".") && answerText.Length < 12) answerText += ".";
        }
        else
        {
            if (answerText.Length >= 12) return;
            answerText += digit;
        }
        ui.SetAnswer(answerText);
    }

    public void Backspace()
    {
        if (!activeOrder) return;
        if (answerText.Length == 0)
        {
            ui.SetAnswer("");
            return;
        }
        answerText = answerText.Substring(0, answerText.Length - 1);
        ui.SetAnswer(answerText);
    }

    public void SubmitAnswer()
    {
        if (!activeOrder) return;
        if (!decimal.TryParse(answerText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal submitted))
        {
            ui.SetStatus("Escribe una respuesta válida.");
            return;
        }

        attempts++;
        bool correct = Math.Abs(submitted - currentOrder.answer) <= 0.01m;
        if (correct)
        {
            CompleteOrder(true, false);
        }
        else if (attempts < 2)
        {
            ui.SetStatus("Incorrecto. Pista: " + currentOrder.hint);
            answerText = "";
            ui.SetAnswer("");
        }
        else
        {
            CompleteOrder(false, false);
        }
    }

    private void CompleteOrder(bool correct, bool timeout)
    {
        if (!activeOrder) return;
        activeOrder = false;

        float relativeTime = Mathf.Clamp01(elapsed / timeLimit);
        if (correct)
        {
            int reward = level * 10;
            coins += reward;
            ui.SetStatus("¡Correcto! +" + reward + " monedas. Respuesta: S/" + currentOrder.answer.ToString("0.00", CultureInfo.InvariantCulture));
        }
        else
        {
            ui.SetStatus(timeout
                ? "Tiempo agotado. Error. Respuesta: S/" + currentOrder.answer.ToString("0.00", CultureInfo.InvariantCulture)
                : "Error tras dos intentos. Respuesta: S/" + currentOrder.answer.ToString("0.00", CultureInfo.InvariantCulture));
        }

        heuristics.Record(correct, relativeTime);
        lastDecision = heuristics.Decide(level);
        level = lastDecision.NewLevel;
        lastRule = lastDecision.Rule.ToString();
        logger.Log(lastDecision.PreviousLevel, correct, elapsed, attempts, lastDecision.Rule);

        UpdateHud();
        UpdateDebug();
        Invoke(nameof(GenerateNextOrder), 1.25f);
    }

    private void GenerateNextOrder()
    {
        if (!sessionActive) return;
        currentOrder = generator.Generate(level);
        timeLimit = level <= 2 ? 60f : (level <= 4 ? 75f : 90f);
        elapsed = 0f;
        attempts = 0;
        answerText = "";
        activeOrder = true;
        ui.SetAnswer("");
        ui.SetOrderText(currentOrder.prompt);
        ui.SetPatience(1f);
        UpdateHud();
    }

    private void UpdateHud()
    {
        int windowCorrect = 0;
        foreach (AdaptiveResult result in heuristics.Window)
            if (result.correct) windowCorrect++;
        ui.SetHud(level, coins, windowCorrect, heuristics.Window.Count);
    }

    private void UpdateDebug()
    {
        ui.SetDebugText(
            "Última regla: " + lastRule + "\n" +
            "Pedidos ventana: " + heuristics.Window.Count + "/5\n" +
            "Aciertos: " + lastDecision.Correct + "\n" +
            "Errores consecutivos: " + heuristics.ConsecutiveErrors + "\n" +
            "Tiempo relativo promedio: " + lastDecision.AverageRelativeTime.ToString("0.00", CultureInfo.InvariantCulture) + "\n" +
            "Nivel anterior/nuevo: " + lastDecision.PreviousLevel + " → " + lastDecision.NewLevel);
    }
}
