
using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class PrinterAlertTrigger2D : MonoBehaviour
{
    [Header("Referências")]
    public EnergyManager energyManager;
    public PlayerMovement playerScript;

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
    public float minAlertInterval = 5f;
    public float maxAlertInterval = 15f;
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

        if (alertSound != null)
            alertSound.Stop();

        StartCoroutine(AlertRoutine());
    }

    void Update()
    {
        if (gameFinished || !alertActive)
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

        Debug.Log("MINIGAME DA IMPRESSORA CONCLUÍDO!");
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
        }
    }
}
