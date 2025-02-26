using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using Debug = UnityEngine.Debug;

[Serializable]
public class TaflPiece
{
    public GameObject Piece;
    public string type, name;
    public int X, Y;
   
    public TaflPiece(GameObject piece,string Type,String Name, int x, int y)
    {
        Piece = piece;
        type = Type;
        name = Name;
        X = x;
        Y = y;
    }
    
    public override string ToString()
    {
        // Shorten piece names
        string shortName;
        if (name.ToLower().Contains("king")) shortName = "WK";
        else if (type.ToLower() == "white") shortName = "W";
        else shortName = "B";

        return $"{shortName} at ({X},{Y})";
    }
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState GameState;
    public GridScript gridScript;
    public SpawnPieces spawnPieces;
    private int turnCount = 0;
    public List<TaflPiece> PieceList= new List<TaflPiece>();
    public bool UseLLM = false;
    
    public event Action<GameState> OnGameStateChanged;
    
    public enum Team {White, Black}

    public Team CurrentTurn;
    
    private void Awake()
    {
        Debug.Log("Game Manager Activated");
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }


    private void Start()
    {
        ChangeState(GameState.GenerateGrid);
    }
    public void ChangeState(GameState newState)
    {
        GameState = newState;

        OnGameStateChanged?.Invoke(newState);
        
        switch (newState)
        {
            case GameState.GenerateGrid:
                gridScript.CreateGrid();
                ChangeState(GameState.SpawnPieces);
                break;
            case GameState.SpawnPieces:
                spawnPieces.RunSpawn();
                foreach (var TaflPece in PieceList)
                {
                    //Debug.Log(TaflPece.name+" Is in square (X"+TaflPece.X.ToString()+",Y"+TaflPece.Y.ToString()+")");
                }
                ChangeState(GameState.Player1Turn);
                break;
            case GameState.Player1Turn:
                // Handle Player 1 turn logic
                CurrentTurn = Team.Black;
                //Debug.Log("Blacks turn");
                break;
            case GameState.Player2Turn:
                CurrentTurn = Team.White;
                // Handle Player 2 turn logic
                //Debug.Log("Whites turn");
                break;
            case GameState.WhiteWin:
                //Debug.Log("White Wins");
                break;
            case GameState.BlackWin:
                //Debug.Log("Black wins");
                break;
            case GameState.BoardRest:
                GridScript.instance.RemoveBoard();
                turnCount = 0;
                PieceList.Clear();
                ChangeState(GameState.GenerateGrid);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
        }
    }
    
    public void ChangeTurn()
    {
        string boardStateBefore = GetBoardStateAsString();
        
        switch (GameState)
        {
            case GameState.Player1Turn:
                ChangeState(GameState.Player2Turn);
                break;
                
            case GameState.Player2Turn:
                ChangeState(GameState.Player1Turn);
                break;
        }

        turnCount++;
        
        // Board state AFTER the move
        string boardStateAfter = GetBoardStateAsString();

        string turnColor = "Black";

        turnColor = turnCount % 2 == 0 ? "White" : "Black";
        
        // Trigger AI commentary
        if (AIBot.Instance != null && UseLLM)
        {
            AIBot.Instance.GenerateCommentary(boardStateBefore, boardStateAfter, turnColor);
        }
    }
    
    public string GetBoardStateAsString()
    {
        return string.Join("\n", PieceList
            .OrderBy(piece => piece.Y)  // Optional: sort by position for clarity
            .ThenBy(piece => piece.X)
            .Select(piece => piece.ToString()));
    }
    
}


public enum GameState
{
    GenerateGrid,
    Player1Turn,
    Player2Turn,
    SpawnPieces,
    WhiteWin,
    BlackWin,
    BoardRest
}
