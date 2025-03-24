using System;
using System.Collections.Generic;
using Seagull.Bar_02.SceneProps;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using static TMPro.TextMeshPro;

using UnityEngine.UI;
public class UIManager : MonoBehaviour
{

    [SerializeField] private GameObject BlackwinScreen, WhitewinScreen;
    [SerializeField] private TextMeshProUGUI TurnText;
    [SerializeField] private Image  TurnColour;
    [SerializeField] private GameObject dialogPrefab;
    [SerializeField] private GameObject Canvas;
    [SerializeField] private GameObject _loadingText;
    [SerializeField] private Transform TextBubbleLayout;
    [SerializeField] private Transform _cameraGameViewPosition;
    [SerializeField] private GameObject _mainMenuUI;
    [SerializeField] private GameObject _turnIndicator;
    public List<GameObject> _textBubbles;
    [SerializeField] private List<GameObject> _lightSources;
    private void Start()
    {
        Debug.Log("Checking for gamemanager");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            Debug.Log("Game manger event set");
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        }
    }

    private void HandleGameStateChanged(GameState newState)
    {
        switch (newState)
        {
            case GameState.BoardRest:
                BlackwinScreen.gameObject.SetActive(false);
                WhitewinScreen.gameObject.SetActive(false);
                break;
            
            case GameState.Player1Turn:
                Debug.Log("Gamestate Black");
                TurnUI("Current Turn: Black", Color.black);
                break;
            case GameState.Player2Turn:
                TurnUI("Current Turn: White", Color.white);
                Debug.Log("Gamestate White");
                break;
            case GameState.BlackWin:
                BlackwinScreen.gameObject.SetActive(true);
                break;
            
            case GameState.WhiteWin:
                WhitewinScreen.gameObject.SetActive(true);
                break;
        }
    }

    private void TurnUI(String Text, Color color)
    {
        TurnText.text = Text;
        TurnColour.color = color;
    }

    public void ActivateLoadingText(bool activeState)
    {
        _loadingText.SetActive(activeState);
    }

    public void SpawnAiTextBubbles(string spectatorName, string dialog, float positionX, float positionY, float interpolationTime)
    {
        // Instantiate inside the Canvas (as a child)
        GameObject newDialogueBubble = Instantiate(dialogPrefab, TextBubbleLayout);
        // Get the RectTransform component
        RectTransform rectTransform = newDialogueBubble.GetComponent<RectTransform>();

        // Set the anchored position (local position in UI space)
        //rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(positionX, 200, interpolationTime), positionY - _textBubbles.Count * 150);

        newDialogueBubble.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = spectatorName;
        newDialogueBubble.transform.Find("Dialogue").GetComponent<TextMeshProUGUI>().text = dialog;

        _textBubbles.Add(newDialogueBubble);
    }

    public void StartGame()
    {
        var mainCameraTransform = Camera.main.transform;
        mainCameraTransform.position = _cameraGameViewPosition.position;
        mainCameraTransform.rotation = _cameraGameViewPosition.rotation;
        
        _mainMenuUI.SetActive(false);
        _turnIndicator.SetActive(true);

        foreach (var lightSource in _lightSources)
        {
            gameObject.SetActive(false);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
