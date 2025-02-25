using System;
using TMPro;
using UnityEngine;
using static TMPro.TextMeshPro;

using UnityEngine.UI;
public class UIManager : MonoBehaviour
{

    [SerializeField] private GameObject BlackwinScreen, WhitewinScreen;
    [SerializeField] private TextMeshProUGUI TurnText;
    [SerializeField] private Image  TurnColour;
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
}
