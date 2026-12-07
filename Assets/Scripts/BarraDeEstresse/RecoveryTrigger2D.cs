
using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class RecoveryTrigger2D : MonoBehaviour
{
    [Header("Configurações")]
    public KeyCode interactKey = KeyCode.E;
    public EnergyManager energyManager;

    public TextMeshProUGUI promptTextCanvas;
    public TextMeshPro promptTextWorld;

    [Header("Recuperação")]
    public float recoveryAmount = 20f;

    [Header("Limite de Uso")]
    public int maxUses = 3;

    private int currentUses = 0;
    private bool isPlayerInRange = false;

    void Start()
    {
        SetPromptActive(false);
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(interactKey))
        {
            DrinkCoffee();
        }
    }

    void DrinkCoffee()
    {
        if (energyManager == null)
        {
            Debug.LogError("EnergyManager não atribuído!");
            return;
        }

        if (currentUses >= maxUses)
        {
            Debug.Log("Este café acabou!");
            return;
        }

        energyManager.ReduceEnergyBy(recoveryAmount);

        currentUses++;

        Debug.Log("Usos restantes: " + (maxUses - currentUses));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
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

    private void SetPromptActive(bool active)
    {
        if (promptTextCanvas != null)
            promptTextCanvas.gameObject.SetActive(active);

        if (promptTextWorld != null)
            promptTextWorld.gameObject.SetActive(active);
    }
}
