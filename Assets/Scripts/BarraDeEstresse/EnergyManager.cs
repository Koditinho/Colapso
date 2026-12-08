
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EnergyManager : MonoBehaviour
{
    [Header("Barra de Energia")]
    public Slider energyBar;

    [Header("Configurações")]
    public float maxEnergy = 100f;
    public float energyPerMinigame = 20f;

    [Header("Game Over")]
    public GameObject gameOverScreen;
    public Button returnButton;
    public string sceneToLoad;

    private float currentEnergy = 0f;
    private bool gameOver = false;

    void Start()
    {
        energyBar.maxValue = maxEnergy;
        energyBar.value = currentEnergy;

        // Esconde a tela de Game Over no início
        if (gameOverScreen != null)
            gameOverScreen.SetActive(false);

        // Configura o botão de retorno
        if (returnButton != null)
            returnButton.onClick.AddListener(ReturnToScene);
    }

    public void AddEnergy()
    {
        if (gameOver) return;

        currentEnergy += energyPerMinigame;

        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);

        energyBar.value = currentEnergy;

        if (currentEnergy >= maxEnergy)
        {
            LoseGame();
        }
    }

    void LoseGame()
    {
        if (gameOver) return;

        gameOver = true;

        Debug.Log("VOCÊ PERDEU!");

        // Mostra a tela de Game Over
        if (gameOverScreen != null)
            gameOverScreen.SetActive(true);

        // Impede o jogador de se movimentar
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();

        if (player != null)
            player.SetCanMove(false);

        // Pausa o jogo
        Time.timeScale = 0f;
    }

    public void ReduceEnergy()
    {
        if (gameOver) return;

        currentEnergy -= energyPerMinigame;

        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);

        energyBar.value = currentEnergy;
    }

    public void ReduceEnergyBy(float amount)
    {
        if (gameOver) return;

        currentEnergy -= amount;

        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);

        energyBar.value = currentEnergy;
    }

    public void AddEnergyBy(float amount)
    {
        if (gameOver) return;

        currentEnergy += amount;

        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);

        energyBar.value = currentEnergy;

        if (currentEnergy >= maxEnergy)
        {
            LoseGame();
        }
    }

    public void ReturnToScene()
    {
        // Retoma o tempo antes de trocar de cena
        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneToLoad);
    }
}
