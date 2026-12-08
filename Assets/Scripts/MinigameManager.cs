
using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameManager : MonoBehaviour
{
    [Header("Minigames em sequência")]
    public GameObject[] minigames;

    [Header("Minigame independente")]
    public MonoBehaviour independentTimer;

    [Header("Cena de conclusão")]
    public string sceneToLoad;

    private int currentMinigameIndex = 0;

    private bool sequenceStarted = false;
    private bool sequenceCompleted = false;
    private bool independentTaskCompleted = false;
    private bool transitionStarted = false;

    private void Awake()
    {
        // Desativa os minigames da sequência
        foreach (GameObject minigame in minigames)
        {
            if (minigame != null)
                minigame.SetActive(false);
        }

        // Se não houver minigame independente,
        // não precisamos esperar por ele.
        independentTaskCompleted = independentTimer == null;
    }

    public void StartMinigames()
    {
        if (sequenceStarted)
            return;

        sequenceStarted = true;
        currentMinigameIndex = 0;

        // Inicia o temporizador independente
        if (independentTimer != null)
        {
            independentTimer.SendMessage(
                "StartTimer",
                SendMessageOptions.DontRequireReceiver
            );
        }

        ActivateCurrentMinigame();
    }

    private void ActivateCurrentMinigame()
    {
        // Pula objetos que não foram atribuídos
        while (currentMinigameIndex < minigames.Length &&
               minigames[currentMinigameIndex] == null)
        {
            currentMinigameIndex++;
        }

        // Todos os minigames da sequência terminaram
        if (currentMinigameIndex >= minigames.Length)
        {
            sequenceCompleted = true;
            Debug.Log("Todos os minigames da sequência foram concluídos!");

            CheckAllTasksCompleted();
            return;
        }

        GameObject current = minigames[currentMinigameIndex];

        current.SetActive(true);

        Debug.Log("Minigame iniciado: " + current.name);
    }

    public void CompleteCurrentMinigame()
    {
        if (!sequenceStarted || sequenceCompleted)
            return;

        if (currentMinigameIndex >= minigames.Length)
            return;

        GameObject current = minigames[currentMinigameIndex];

        if (current != null)
            current.SetActive(false);

        currentMinigameIndex++;

        ActivateCurrentMinigame();
    }

    // Chamado quando o minigame independente terminar
    public void CompleteIndependentTask()
    {
        if (independentTaskCompleted)
            return;

        independentTaskCompleted = true;

        Debug.Log("Minigame independente concluído!");

        CheckAllTasksCompleted();
    }

    private void CheckAllTasksCompleted()
    {
        if (transitionStarted)
            return;

        if (sequenceCompleted && independentTaskCompleted)
        {
            transitionStarted = true;

            Debug.Log("TODAS AS TAREFAS FORAM CONCLUÍDAS!");

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
