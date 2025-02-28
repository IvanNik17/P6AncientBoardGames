using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movegamepieces : MonoBehaviour
{
    public InputAction  InteractAction;
    [SerializeField] private GameObject InterActionPiece;
    private List<GameObject> MoveRange=new List<GameObject>();
    public GridScript gridScript;
    
    GridCell PreviousCell = null;
    private void OnEnable()
    {
        InteractAction = new InputAction (binding: "<Mouse>/leftButton");
        InteractAction.Enable();
        InteractAction.performed += OnInteract;

    }
    
    private void OnDisable()
    {
        InteractAction.performed -= OnInteract;
        InteractAction.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
           
            if (hit.collider.CompareTag("tile"))
            {
                
                GridCell TargetCell = hit.collider.gameObject.GetComponent<GridCell>();
                //Debug.Log(hit.collider.gameObject.name);
                if (TargetCell.objectinThisGridSpace!=null)
                {
                    InterActionPiece =TargetCell.objectinThisGridSpace.gameObject;
                    if (InterActionPiece.GetComponent<KillScript>().pieceTeam == GameManager.Instance.CurrentTurn)
                    {
                        HighlightMoveRange();
                        //Debug.Log(TargetCell.objectinThisGridSpace.name);
                        PreviousCell = TargetCell;
                    }
                    else
                    {
                        InteractAction = null;
                    }
                }
                
                if (InterActionPiece != null&&TargetCell.objectinThisGridSpace==null)
                {
                    GameObject clickedObject = hit.collider.gameObject;
                    if (MoveRange.Contains(clickedObject))
                    {
                        InterActionPiece.transform.position = clickedObject.transform.position;
                        RemoveHighlight();
                        //GridCell TargetCell = clickedObject.GetComponent<GridCell>();
                        UpdatePosition(InterActionPiece,TargetCell.GetPosition());
                        InterActionPiece.transform.SetParent(clickedObject.transform);
                        clickedObject.GetComponent<GridCell>().objectinThisGridSpace = InterActionPiece;
                        MoveRange.Clear();
                        InterActionPiece.GetComponent<KillScript>().KillCheck();
                        CheckWhiteWin(clickedObject.GetComponent<GridCell>(),InterActionPiece.GetComponent<KillScript>());
                        PreviousCell.objectinThisGridSpace = null;
                        InterActionPiece = null;
                        GameManager.Instance.ChangeTurn();
                    }
                }
            }
        }
    }


    private void CheckWhiteWin(GridCell cell, KillScript team)
    {
        if (cell.isGoal&&team.IsKing)
        {
            GameManager.Instance.ChangeState(GameState.WhiteWin);
        }
    }
    
    private void UpdatePosition(GameObject piece, Vector2Int newPos)
    {
        foreach (TaflPiece GamePiece in GameManager.Instance.PieceList)
        {
            if (GamePiece.Piece == piece)
            {
                GameManager.Instance.RegisterMove(GamePiece, GamePiece.X, GamePiece.Y, newPos.x, newPos.y);
                GamePiece.X = newPos.x;
                GamePiece.Y = newPos.y;
                break;
            }
        }
    }
    private void RemoveHighlight()
    {
        foreach (var gameObject in MoveRange)
        {
            gameObject.GetComponent<GridCell>().unset_move_highlight();
        }
    }
    private void HighlightMoveRange()
    {
        RemoveHighlight();
        MoveRange.Clear();
        if (InterActionPiece == null) return;

        GridCell currentCell = InterActionPiece.GetComponentInParent<GridCell>();
        if (currentCell == null) return;

        Vector2Int piecePosition = currentCell.GetPosition();

        // Check movement in four directions: Up, Down, Left, Right
        checkDirection(piecePosition, 1, 0);  // Right
        checkDirection(piecePosition, -1, 0); // Left
        checkDirection(piecePosition, 0, 1);  // Up
        checkDirection(piecePosition, 0, -1); // Down
    }

    private void checkDirection(Vector2Int startPos, int XDir, int YDir)
    {
        int x = startPos.x + XDir;
        int y = startPos.y + YDir;

        while (x>= 0 && x < 11 && y >= 0 && y < 11)
        {
            GameObject targetTile = gridScript.gameGrid[x, y];
            if(!targetTile.GetComponent<GridCell>().Walkable())
                break;
            if (!InterActionPiece.GetComponent<KillScript>().IsKing && targetTile.GetComponent<GridCell>().isKingOnly)
            {
                x += XDir;
                y += YDir;
                if (x>= 0 && x < 11 && y >= 0 && y < 11)
                {
                    targetTile = gridScript.gameGrid[x, y];
                }
                else
                {
                    break;
                }
            }
            
            
            targetTile.GetComponent<GridCell>().set_move_highlight();
            MoveRange.Add(targetTile);
            x += XDir;
            y += YDir;
        }
    }
    
}
