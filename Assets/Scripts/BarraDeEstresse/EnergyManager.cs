
using UnityEngine;
using UnityEngine.UI;

public class EnergyManager : MonoBehaviour
{
    [Header("Barra de Energia")]
    public Slider energyBar;

    [Header("Configurações")]
    public float maxEnergy = 100f;
    public float energyPerMinigame = 20f;

    private float currentEnergy = 0f;
    private bool gameOver = false;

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
        gameOver = true;

        Debug.Log("VOCÊ PERDEU!");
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


    void Start()
    {
        energyBar.maxValue = maxEnergy;
        energyBar.value = currentEnergy;
    }
}
