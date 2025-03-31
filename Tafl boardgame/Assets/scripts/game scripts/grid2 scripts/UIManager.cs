using System;
using System.Collections.Generic;
using Seagull.Bar_02.SceneProps;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using static TMPro.TextMeshPro;

using UnityEngine.UI;
public class UiManager : MonoBehaviour
{

    [SerializeField] private GameObject _blackwinScreen, _whitewinScreen;
    [SerializeField] private TextMeshProUGUI _turnText;
    [SerializeField] private Image  _turnColour;
    [SerializeField] private GameObject _dialogPrefab;
    [SerializeField] private GameObject _canvas;
    [SerializeField] private GameObject _loadingText;
    [SerializeField] private Transform _textBubbleLayout;
    [SerializeField] private Transform _cameraGameViewPosition;
    [SerializeField] private GameObject _mainMenuUi;
    [SerializeField] private GameObject _turnIndicator;
    [SerializeField] private GameObject _tutorialCanvas;
    public List<GameObject> TextBubbles;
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
                _blackwinScreen.gameObject.SetActive(false);
                _whitewinScreen.gameObject.SetActive(false);
                break;
            
            case GameState.Player1Turn:
                Debug.Log("Gamestate Black");
                TurnUi("Current Turn: Black");
                break;
            case GameState.Player2Turn:
                TurnUi("Current Turn: White");
                Debug.Log("Gamestate White");
                break;
            case GameState.BlackWin:
                _blackwinScreen.gameObject.SetActive(true);
                break;
            
            case GameState.WhiteWin:
                _whitewinScreen.gameObject.SetActive(true);
                break;
        }
    }

    private void TurnUi(String text)
    {
        _turnText.text = text;
    }

    public void ActivateLoadingText(bool activeState)
    {
        _loadingText.SetActive(activeState);
    }

    public void SpawnAiTextBubbles(string spectatorName, string dialog)
    {
        // Instantiate inside the Canvas (as a child)
        GameObject newDialogueBubble = Instantiate(_dialogPrefab, _textBubbleLayout);

        newDialogueBubble.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = spectatorName;
        newDialogueBubble.transform.Find("Dialogue").GetComponent<TextMeshProUGUI>().text = dialog;

        TextBubbles.Add(newDialogueBubble);
    }

    public void StartGame()
    {
        var mainCameraTransform = Camera.main.transform;
        mainCameraTransform.position = _cameraGameViewPosition.position;
        mainCameraTransform.rotation = _cameraGameViewPosition.rotation;
        
        _mainMenuUi.SetActive(false);
        _turnIndicator.SetActive(true);

        foreach (var lightSource in _lightSources)
        {
            gameObject.SetActive(false);
        }
        _canvas.SetActive(true);
        _tutorialCanvas.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
