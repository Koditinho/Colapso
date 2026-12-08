
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System;
using System.Collections;


public class StampingManager : MonoBehaviour
{
    [Header("Interface")]
    public GameObject stampingPanel;
    public TextMeshProUGUI sheetCounterText;
    public TextMeshProUGUI paperPhraseText;

    [Header("Área de Clique")]
    public Button paperButton;
    public RectTransform paperRect;

    [Header("Carimbo Físico")]
    public GameObject stampVisual;
    public float stampDuration = 0.3f;

    [Header("Marca do Carimbo")]
    public GameObject stampMark;
    public RectTransform stampMarkRect;

    [Header("Frases")]
    [TextArea(2, 4)]
    public string[] phrases;

    [Header("Configurações")]
    [Range(1, 7)]
    public int minSheets = 1;

    [Range(1, 7)]
    public int maxSheets = 7;

    public float delayBetweenSheets = 0.8f;

    private int currentSheet;
    private int totalSheets;
    private int lastPhraseIndex = -1;

    private bool isRunning;
    private bool isProcessing;

    private Action onCompleted;


    void Start()
    {
        if (stampingPanel != null)
            stampingPanel.SetActive(false);

        if (stampVisual != null)
            stampVisual.SetActive(false);

        if (stampMark != null)
            stampMark.SetActive(false);
    }

    public bool StartMiniGame(Action completedCallback)
    {
        if (isRunning)
            return false;

        if (stampingPanel == null ||
            paperButton == null ||
            paperRect == null ||
            sheetCounterText == null ||
            paperPhraseText == null ||
            stampMark == null ||
            stampMarkRect == null)
        {
            Debug.LogError("StampingManager: Existem referências faltando!");
            return false;
        }

        onCompleted = completedCallback;

        minSheets = Mathf.Clamp(minSheets, 1, 7);
        maxSheets = Mathf.Clamp(maxSheets, minSheets, 7);

        totalSheets = UnityEngine.Random.Range(
            minSheets, maxSheets + 1
        );

        currentSheet = 0;
        lastPhraseIndex = -1;
        isRunning = true;

        stampingPanel.SetActive(true);

        LoadNextSheet();

        Debug.Log("Quantidade de folhas: " + totalSheets);

        return true;
    }

    public void StampAt(Vector2 screenPosition)
    {
        if (!isRunning || isProcessing)
            return;

        isProcessing = true;
        paperButton.interactable = false;

        Canvas canvas = paperRect.GetComponentInParent<Canvas>();

        Camera uiCamera = null;

        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = canvas.worldCamera;
        }

        Vector2 localPoint;

        bool insidePaper = RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                paperRect,
                screenPosition,
                uiCamera,
                out localPoint
            );

        if (!insidePaper)
        {
            isProcessing = false;
            paperButton.interactable = true;
            return;
        }

        stampMarkRect.anchoredPosition = localPoint;

        stampMark.SetActive(true);

        if (stampVisual != null)
            stampVisual.SetActive(true);

        StartCoroutine(WaitForNextSheet());
    }

    void LoadNextSheet()
    {
        if (currentSheet >= totalSheets)
        {
            FinishMiniGame();
            return;
        }

        currentSheet++;

        isProcessing = false;

        if (stampMark != null)
            stampMark.SetActive(false);

        if (stampVisual != null)
            stampVisual.SetActive(false);

        sheetCounterText.text =
            currentSheet + " / " + totalSheets;

        ChangePhrase();

        paperButton.interactable = true;
    }

    void ChangePhrase()
    {
        if (phrases == null || phrases.Length == 0)
        {
            paperPhraseText.text = "Documento sem texto.";
            return;
        }

        int newIndex;

        if (phrases.Length == 1)
        {
            newIndex = 0;
        }
        else
        {
            do
            {
                newIndex = UnityEngine.Random.Range(
                    0, phrases.Length
                );
            }
            while (newIndex == lastPhraseIndex);
        }

        lastPhraseIndex = newIndex;
        paperPhraseText.text = phrases[newIndex];
    }

    IEnumerator WaitForNextSheet()
    {
        yield return new WaitForSeconds(stampDuration);

        if (stampVisual != null)
            stampVisual.SetActive(false);

        float remainingDelay = Mathf.Max(
            0f, delayBetweenSheets - stampDuration
        );

        yield return new WaitForSeconds(remainingDelay);

        LoadNextSheet();
    }

    void FinishMiniGame()
    {
        isRunning = false;

        stampingPanel.SetActive(false);

        Action callback = onCompleted;
        onCompleted = null;

        callback?.Invoke();

        FindAnyObjectByType<MinigameManager>()
        .CompleteCurrentMinigame();

        Debug.Log("Minigame de carimbo concluído!");
    }
}
