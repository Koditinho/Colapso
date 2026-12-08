
using UnityEngine;

public class MinigameManager : MonoBehaviour
{
    [Header("Minigames em sequência")]
    public GameObject[] minigames;

    [Header("Minigame independente")]
    public GameObject independentMinigame;

    private int currentMinigameIndex = 0;
    private bool sequenceStarted = false;

    private void Awake()
    {
        // Desativa os minigames da sequência
        foreach (GameObject minigame in minigames)
        {
            if (minigame != null)
                minigame.SetActive(false);
        }

        // Desativa o minigame independente
        if (independentMinigame != null)
            independentMinigame.SetActive(false);
    }

    public void StartMinigames()
    {
        if (sequenceStarted)
            return;

        sequenceStarted = true;
        currentMinigameIndex = 0;

        // Inicia o minigame independente
        if (independentMinigame != null)
            independentMinigame.SetActive(true);

        // Inicia a sequência normal
        ActivateCurrentMinigame();
    }

    private void ActivateCurrentMinigame()
    {
        if (currentMinigameIndex >= minigames.Length)
        {
            Debug.Log("TODOS OS MINIGAMES DA SEQUÊNCIA FORAM CONCLUÍDOS!");
            return;
        }

        GameObject current = minigames[currentMinigameIndex];

        if (current != null)
        {
            current.SetActive(true);
            Debug.Log("Minigame iniciado: " + current.name);
        }
    }

    public void CompleteCurrentMinigame()
    {
        if (!sequenceStarted)
            return;

        if (currentMinigameIndex >= minigames.Length)
            return;

        GameObject current = minigames[currentMinigameIndex];

        if (current != null)
            current.SetActive(false);

        currentMinigameIndex++;

        ActivateCurrentMinigame();
    }
}
