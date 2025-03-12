using System;
using UnityEditor.Analytics;
using UnityEngine;

public class GridScript : MonoBehaviour
{
    public static GridScript instance;
    private int length = 11;
    private int width = 11;
    public float gridspacesize = 1f;

    [SerializeField] private GameObject Tile;
    [SerializeField] private Material kingOnlyMaterial;
    public GameObject[,] gameGrid;
    [SerializeField] private Transform PiecesParent;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    //uses forlops to instaciates gridcells based the specified length and width
    public void CreateGrid()
    {
        gameGrid = new GameObject[length, width];

        for (int y=0; y < length; y++)
        {
            for (int x = 0; x < width; x++)
            {
                gameGrid[x,y]=Instantiate(Tile, new Vector3(transform.position.x + x * gridspacesize, transform.position.y, transform.position.z + y * gridspacesize), Quaternion.identity);
                gameGrid[x, y].GetComponent<GridCell>().setPosition(x, y);
                gameGrid[x, y].transform.parent = transform;
                gameGrid[x, y].gameObject.name = "grid space(x" + x.ToString() + ", Y" + y.ToString() + ")";
                if ((x == 0 && y == 0) || (x == 0 && y == length - 1) || (x == width - 1 && y == length - 1) ||
                    (x == width - 1 && y == 0))
                {
                    gameGrid[x, y].GetComponent<GridCell>().isGoal = true;
                    gameGrid[x, y].GetComponent<GridCell>().isKingOnly = true;
                    ChangeMaterial(x,y);
                }
            }
        }
    }

    public void PlaceGamePiece(int x_position, int y_position, GameObject Prefab, String type)
    {
        if (x_position >= 0 && x_position < 12 && y_position >= 0 && y_position < 12)
        {
            Vector3 position = new Vector3(transform.position.x + x_position * gridspacesize, transform.position.y + 0.2f,
                transform.position.z + y_position * gridspacesize);
            GameObject gamePiece = Instantiate(Prefab, position, Quaternion.identity);
            gamePiece.gameObject.name = Prefab.name + "(x" + x_position + ", Y" + y_position + ")";
            //gamePiece.transform.parent = PiecesParent;
            gameGrid[x_position,y_position].GetComponent<GridCell>().SetObjectInThisSpace(gamePiece);
            GameManager.Instance.PieceList.Add(new TaflPiece(gamePiece, type, gamePiece.gameObject.name,x_position,y_position));
            if (Prefab.gameObject.name=="King Piece")
            {
                gameGrid[x_position,y_position].GetComponent<GridCell>().isKingOnly=true;
                ChangeMaterial(x_position,y_position);
            }
        }
    }

    public GameObject GetPieceAt(int x, int y)
    {
        if (x >= 0 && x < length && y >= 0 && y < width)
        {
            GridCell cell = gameGrid[x, y].GetComponent<GridCell>();
            return cell != null ? cell.objectinThisGridSpace : null;
        }

        return null;
    }

    public GridCell GetGridPosition(int x, int y)
    {
        if (x >= 0 && x < length && y >= 0 && y < width)
        {
            GridCell cell = gameGrid[x, y].GetComponent<GridCell>();
            return cell;
        }

        return null;
    }
    
    private void ChangeMaterial(int x, int y)
    {
        
        Transform planeChild = gameGrid[x, y].transform.Find("Plane"); // Ensure "Plane" is the correct name
        if (planeChild != null)
        {
            Renderer planeRenderer = planeChild.GetComponent<Renderer>();
            if (planeRenderer != null && kingOnlyMaterial != null)
            {
                planeRenderer.material = kingOnlyMaterial;
            }
        }
    }

    public bool isEdge(int x, int y)
    {
        return x == 0 || x == width - 1 || y == 0 || y == length - 1;
    }

    public void RemoveBoard()
    {
        foreach (var tile in gameGrid)
        {
            Destroy(tile);
        }
    }
}
