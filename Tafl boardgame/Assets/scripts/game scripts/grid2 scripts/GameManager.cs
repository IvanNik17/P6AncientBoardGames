using System;
using System.Collections.Generic;
using System.Diagnostics;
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
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState GameState;
    public GridScript gridScript;
    public SpawnPieces spawnPieces;

    public List<TaflPiece> PieceList= new List<TaflPiece>();
    
    private void Awake()
    {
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
                break;
            case GameState.Player1Turn:
                // Handle Player 1 turn logic
                break;
            case GameState.Player2Turn:
                // Handle Player 2 turn logic
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
        }
    }
}


public enum GameState
{
    GenerateGrid,
    Player1Turn,
    Player2Turn,
    SpawnPieces
}
