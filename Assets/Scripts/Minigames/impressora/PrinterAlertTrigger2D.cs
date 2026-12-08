
using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class PrinterAlertTrigger2D : MonoBehaviour
{
    [Header("Referências")]
    public EnergyManager energyManager;
    public PlayerMovement playerScript;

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

        StartCoroutine(AlertRoutine());
    }

    void Update()
    {
        if (gameFinished)
            return;

        // Mostra o E somente se houver alerta
        // e o jogador estiver dentro do alcance.
        SetPromptActive(alertActive && playerInRange);

        if (!alertActive)
            return;

        // Contagem regressiva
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

        // Interação com a impressora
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

        Debug.Log("ALERTA DA IMPRESSORA INICIADO!");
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
    }

    // Controla os dois tipos de aviso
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

            Debug.Log("PLAYER ENTROU NO ALCANCE DA IMPRESSORA!");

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
