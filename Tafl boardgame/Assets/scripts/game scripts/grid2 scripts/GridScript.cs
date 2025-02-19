using System;
using UnityEditor.Analytics;
using UnityEngine;

public class GridScript : MonoBehaviour
{
    //public static GridScript instance;
    private int length = 11;
    private int width = 11;
    public float gridspacesize = 1f;

    [SerializeField] private GameObject Tile;
    private GameObject[,] gameGrid;
    [SerializeField] private Transform PiecesParent;



    //uses forlops to instaciates gridcells based the specified length and width
    public void CreateGrid()
    {
        gameGrid = new GameObject[length, width];

        for (int y=0; y < length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                gameGrid[x,y]=Instantiate(Tile, new Vector3(x * gridspacesize, transform.position.y, y * gridspacesize), Quaternion.identity);
                gameGrid[x, y].GetComponent<GridCell>().setPosition(x, y);
                gameGrid[x, y].transform.parent = transform;
                gameGrid[x, y].gameObject.name = "grid space(x" + x.ToString() + ", Y" + y.ToString() + ")";
            }
        }
    }

    public void PlaceGamePiece(int x_position, int y_position, GameObject Prefab, String type)
    {
        if (x_position >= 0 && x_position < 12 && y_position >= 0 && y_position < 12)
        {
            Vector3 position = new Vector3(x_position * gridspacesize, transform.position.y + 0.1f,
                y_position * gridspacesize);
            GameObject gamePiece = Instantiate(Prefab, position, Quaternion.identity);
            gamePiece.gameObject.name = Prefab.ToString() + "(x" + x_position + ", Y" + y_position + ")";
            //gamePiece.transform.parent = PiecesParent;
            gameGrid[x_position,y_position].GetComponent<GridCell>().SetObjectInThisSpace(Prefab);
            GameManager.Instance.PieceList.Add(new TaflPiece(gamePiece, type, gamePiece.gameObject.name,x_position,y_position));
        }
    }
    
}
