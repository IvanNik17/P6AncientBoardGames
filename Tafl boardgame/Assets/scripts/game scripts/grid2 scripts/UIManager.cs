using System;
using System.Collections;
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
    [SerializeField] private Queue<FadingScript> writingQueue = new(); // Queue to manage bubbles in writing order
    [SerializeField] private List<GameObject> _lightSources;
    public FadingScript TextBubbleToUpdate = null;
    [SerializeField] private List<Portrait> _portraits;
    [SerializeField] private Dictionary<string, Sprite> _characterPortraitsDictionary;
    public bool DoneWriting;
    private bool isWriting;

    private void Start()
    {
        Debug.Log("Checking for gamemanager");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            Debug.Log("Game manger event set");
        }

        _characterPortraitsDictionary = new Dictionary<string, Sprite>();

        foreach (var entry in _portraits)
        {
            _characterPortraitsDictionary[entry.characterName] = entry.portrait;
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        }
    }
    [Serializable]
    public class Portrait
    {
        public string characterName;
        public Sprite portrait;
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

    private void SetPortrait(string characterName, FadingScript fadingScript)
    {
        if (_characterPortraitsDictionary.TryGetValue(characterName, out Sprite portrait))
        {
            fadingScript._characterImage.sprite = portrait;
        }
        else
        {
            Debug.LogWarning($"No portrait found for: {characterName}");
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

    public FadingScript SpawnAiTextBubbles(string spectatorName)
    {
        // Instantiate inside the Canvas (as a child)
        GameObject newDialogueBubble = Instantiate(_dialogPrefab, _textBubbleLayout);
        TextBubbles.Add(newDialogueBubble);
        FadingScript newFadingScript = newDialogueBubble.GetComponent<FadingScript>();

        // Set up the dialogue bubble's properties
        newFadingScript._name.text = spectatorName;
        SetPortrait(spectatorName, newFadingScript);
        
        writingQueue.Enqueue(newFadingScript);

        if (!isWriting)
        {
            isWriting = true;
            StartCoroutine(WriteToBubble());
        }

        return newFadingScript;
    }
    
    public void MoveToNextBubble()
    {
        // Find the next bubble in the list that is not completed yet
        for (int i = 0; i < TextBubbles.Count; i++)
        {
            FadingScript fadingScript = TextBubbles[i].GetComponent<FadingScript>();

            // If we find the next bubble that isn't completed
            if (!fadingScript.WritingResponse)
            {
                // Set this as the current writing bubble
                TextBubbleToUpdate = fadingScript;
                break;
            }
        }
    }

    public void UpdateDialogText(string reply, FadingScript targetBubble)
    {
        if (targetBubble != null)
        {
            targetBubble._dialogue.text = reply;
        }
    }
    
    private IEnumerator WriteToBubble()
    {
        while (writingQueue.Count > 0)
        {
            FadingScript currentFadingScript = writingQueue.Dequeue(); // Use Dequeue here directly
            currentFadingScript.WritingResponse = true;

            Debug.Log("Waiting for AI to finish writing...");
            yield return new WaitUntil(() => DoneWriting);

            DoneWriting = false;

            currentFadingScript.WritingResponse = false;

            // Don't call MoveToNextBubble() — we're handling queue order directly here

            if (writingQueue.Count > 0)
                yield return new WaitForSeconds(1f);
        }
// Done with all bubbles
        isWriting = false;
    }

    
    public void RemoveFadedBubble(GameObject bubble)
    {
        TextBubbles.Remove(bubble);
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
            lightSource.SetActive(false);
        }
        _canvas.SetActive(true);
        _tutorialCanvas.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
