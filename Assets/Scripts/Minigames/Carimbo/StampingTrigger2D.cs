
using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class StampingTrigger2D : MonoBehaviour
{
    [Header("Referências")]
    public StampingManager stampingManager;
    public EnergyManager energyManager;
    public KeyCode interactKey = KeyCode.E;

    [Header("Controle do Jogador")]
    public PlayerMovement playerScript;

    [Header("Aviso de Interação")]
    public TextMeshProUGUI promptTextCanvas;
    public TextMeshPro promptTextWorld;

    private bool isPlayerInRange = false;
    private bool isMiniGameRunning = false;

    void Start()
    {
        SetPromptActive(false);
    }

    void Update()
    {
        if (isPlayerInRange &&
            !isMiniGameRunning &&
            Input.GetKeyDown(interactKey))
        {
            StartMiniGame();
        }
    }

    void StartMiniGame()
    {
        if (stampingManager == null)
        {
            Debug.LogError("StampingManager não atribuído!");
            return;
        }

        if (energyManager == null)
        {
            Debug.LogError("EnergyManager não atribuído!");
            return;
        }

        if (playerScript == null)
        {
            Debug.LogError("PlayerMovement não atribuído!");
            return;
        }

        bool started = stampingManager.StartMiniGame(HandleSuccess);

        if (!started)
            return;

        isMiniGameRunning = true;

        SetPromptActive(false);

        playerScript.SetCanMove(false);
    }

    void HandleSuccess()
    {
        if (energyManager != null)
        {
            energyManager.AddEnergy();
        }

        isMiniGameRunning = false;

        if (playerScript != null)
        {
            playerScript.SetCanMove(true);
        }

        if (isPlayerInRange)
        {
            SetPromptActive(true);
        }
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
            if (playerScript == null)
                playerScript = collision.GetComponent<PlayerMovement>();

            isPlayerInRange = true;

            if (!isMiniGameRunning)
                SetPromptActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            SetPromptActive(false);
        }
    }
}
