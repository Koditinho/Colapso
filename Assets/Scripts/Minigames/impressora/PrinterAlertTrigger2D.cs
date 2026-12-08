
using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class PrinterAlertTrigger2D : MonoBehaviour
{
    [Header("Referências")]
    public EnergyManager energyManager;
    public PlayerMovement playerScript;
    public MinigameManager minigameManager;

    [Header("Aviso de Interação")]
    public TextMeshProUGUI promptTextCanvas;
    public TextMeshPro promptTextWorld;

    [Header("Alerta Visual")]
    public GameObject printerAlert;

    [Header("Notificação")]
    public GameObject notificationPanel;
    public TextMeshProUGUI notificationText;

    [Header("Som")]
    public AudioSource alertSound;

    [Header("Interação")]
    public KeyCode interactKey = KeyCode.E;

    [Header("Tempo")]
    public float minAlertInterval = 120f;
    public float maxAlertInterval = 300f;
    public float responseTime = 10f;

    [Header("Configurações")]
    public int maxAlerts = 5;
    public float stressPenalty = 30f;

    private int alertsCount = 0;
    private bool playerInRange = false;
    private bool alertActive = false;
    private bool penaltyApplied = false;
    private bool gameFinished = false;
    private bool timerStarted = false;

    private float timer;

    void Start()
    {
        GetComponent<Collider2D>().isTrigger = true;

        if (printerAlert != null)
            printerAlert.SetActive(false);

        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        SetPromptActive(false);

        if (alertSound != null)
            alertSound.Stop();

        // O temporizador NÃO começa aqui.
    }

    // Chamado pelo MinigameManager depois da conversa com Djabu
    public void StartTimer()
    {
        if (timerStarted || gameFinished)
            return;

        timerStarted = true;

        StartCoroutine(AlertRoutine());

        Debug.Log("TEMPORIZADOR DA IMPRESSORA INICIADO!");
    }

    void Update()
    {
        if (gameFinished || !timerStarted)
            return;

        SetPromptActive(alertActive && playerInRange);

        if (!alertActive)
            return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;

            if (notificationText != null)
            {
                notificationText.text =
                    "IMPRESSORA COM ERRO!\n" +
                    "Tempo: " + Mathf.CeilToInt(timer) + "s";
            }

            if (timer <= 0)
            {
                timer = 0;
                ApplyPenalty();
            }
        }

        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            ResolveAlert();
        }
    }

    IEnumerator AlertRoutine()
    {
        while (alertsCount < maxAlerts && !gameFinished)
        {
            float waitTime = Random.Range(
                minAlertInterval,
                maxAlertInterval
            );

            yield return new WaitForSeconds(waitTime);

            if (gameFinished)
                yield break;

            StartAlert();

            yield return new WaitUntil(
                () => !alertActive || gameFinished
            );
        }

        if (!gameFinished)
            FinishMiniGame();
    }

    void StartAlert()
    {
        alertsCount++;

        alertActive = true;
        penaltyApplied = false;
        timer = responseTime;

        if (printerAlert != null)
            printerAlert.SetActive(true);

        if (notificationPanel != null)
            notificationPanel.SetActive(true);

        if (alertSound != null)
            alertSound.Play();

        UpdateNotification();

        Debug.Log("Alerta da impressora: " +
            alertsCount + "/" + maxAlerts);
    }

    void ApplyPenalty()
    {
        if (penaltyApplied)
            return;

        penaltyApplied = true;

        if (energyManager != null)
            energyManager.AddEnergyBy(stressPenalty);
        else
            Debug.LogError("EnergyManager não atribuído!");

        if (notificationText != null)
        {
            notificationText.text =
                "TEMPO ESGOTADO!\n+30 DE ESTRESSE";
        }
    }

    void ResolveAlert()
    {
        alertActive = false;

        if (printerAlert != null)
            printerAlert.SetActive(false);

        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        if (alertSound != null)
            alertSound.Stop();

        SetPromptActive(false);

        Debug.Log("Alerta resolvido! " +
            alertsCount + "/" + maxAlerts);
    }

    void UpdateNotification()
    {
        if (notificationText != null)
        {
            notificationText.text =
                "IMPRESSORA COM ERRO!\n" +
                "Tempo: " + Mathf.CeilToInt(timer) + "s";
        }
    }

    void FinishMiniGame()
    {
        if (gameFinished)
            return;

        gameFinished = true;
        alertActive = false;

        if (printerAlert != null)
            printerAlert.SetActive(false);

        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        if (alertSound != null)
            alertSound.Stop();

        SetPromptActive(false);

        Debug.Log("MINIGAME DA IMPRESSORA CONCLUÍDO!");

        // Avisa o MinigameManager que a tarefa terminou
        if (minigameManager == null)
            minigameManager = FindAnyObjectByType<MinigameManager>();

        if (minigameManager != null)
            minigameManager.CompleteIndependentTask();
        else
            Debug.LogError("MinigameManager não encontrado!");
    }

    void SetPromptActive(bool active)
    {
        if (promptTextCanvas != null)
            promptTextCanvas.gameObject.SetActive(active);

        if (promptTextWorld != null)
            promptTextWorld.gameObject.SetActive(active);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;

            if (playerScript == null)
                playerScript = collision.GetComponent<PlayerMovement>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            SetPromptActive(false);
        }
    }
}
