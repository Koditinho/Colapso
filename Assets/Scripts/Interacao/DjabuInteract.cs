
using UnityEngine;

public class DjabuInteract : MonoBehaviour, IInteractable
{
    private bool PlayerIn = false;
    private bool dialogueFinished = false;

    private DialogueSystem dialogueSystem;
    private MinigameManager minigameManager;

    private void Awake()
    {
        dialogueSystem = FindAnyObjectByType<DialogueSystem>();
        minigameManager = FindAnyObjectByType<MinigameManager>();

        if (dialogueSystem != null)
        {
            dialogueSystem.DialogueFinished += OnDialogueFinished;
        }
    }

    public void Interact()
    {
        if (dialogueFinished)
            return;

        if (dialogueSystem != null && dialogueSystem.IsDisabled())
        {
            dialogueSystem.Next();
        }
    }

    private void Update()
    {
        if (PlayerIn && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void OnDialogueFinished()
    {
        if (dialogueFinished)
            return;

        dialogueFinished = true;

        if (minigameManager != null)
        {
            minigameManager.StartMinigames();

            Debug.Log("DIÁLOGOS CONCLUÍDOS! MINIGAMES INICIADOS!");
        }
        else
        {
            Debug.LogError("MinigameManager não encontrado!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerIn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerIn = false;
        }
    }

    private void OnDestroy()
    {
        if (dialogueSystem != null)
        {
            dialogueSystem.DialogueFinished -= OnDialogueFinished;
        }
    }
}
