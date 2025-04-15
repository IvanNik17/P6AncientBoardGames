using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movegamepieces : MonoBehaviour
{
    public InputAction InteractAction;
    [SerializeField] private GameObject InterActionPiece;
    private List<GameObject> MoveRange = new List<GameObject>();
    private List<GameObject> MoveRange2 = new List<GameObject>();
    private List<GameObject> MoveRange3 = new List<GameObject>();
    public GridScript gridScript;

    GridCell PreviousCell = null;

    private void OnEnable()
    {
        InteractAction = new InputAction(binding: "<Mouse>/leftButton");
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
                if (TargetCell.objectinThisGridSpace != null)
                {
                    if (TargetCell.objectinThisGridSpace.GetComponent<KillScript>().pieceTeam == GameManager.Instance.CurrentTurn)
                    {
                        InterActionPiece = TargetCell.objectinThisGridSpace.gameObject;
                        HighlightMoveRange();
                        PreviousCell = TargetCell;
                    }
                    
                    else
                    {
                        InteractAction = null;
                    }
                }

                if (InterActionPiece != null && TargetCell.objectinThisGridSpace == null)
                {
                    GameObject clickedObject = hit.collider.gameObject;
                    if (MoveRange.Contains(clickedObject))
                    {
                        Vector3 modify = new Vector3(0, 0.2f, 0);
                        //InterActionPiece.transform.position = clickedObject.transform.position+modify;

                        StartCoroutine(MoveGamePieceSmoothly(InterActionPiece, clickedObject.transform.position+modify, clickedObject));
                        /*
                        RemoveHighlight();
                        //GridCell TargetCell = clickedObject.GetComponent<GridCell>();
                        UpdatePosition(InterActionPiece, TargetCell.GetPosition());
                        InterActionPiece.transform.SetParent(clickedObject.transform);
                        clickedObject.GetComponent<GridCell>().objectinThisGridSpace = InterActionPiece;
                        MoveRange.Clear();
                        InterActionPiece.GetComponent<KillScript>().KillCheck();
                        if (InterActionPiece.GetComponent<KillScript>().pieceTeam == GameManager.Team.Black)
                        {
                            Debug.Log("checking encirclement");
                            Debug.Log("Encirclement is " + CheckUnbrokenCircle());
                        }

                        CheckWhiteWin(clickedObject.GetComponent<GridCell>(),
                            InterActionPiece.GetComponent<KillScript>());
                        PreviousCell.objectinThisGridSpace = null;
                        InterActionPiece = null;
                        GameManager.Instance.ChangeTurn();
                        */


                    }
                }

            }



        }
    }


    private void CompleteMove(GameObject piece, GameObject Target)
    {
        RemoveHighlight();
        GridCell TargetCell = Target.GetComponent<GridCell>();
        UpdatePosition(piece, TargetCell.GetPosition());
        piece.transform.SetParent(TargetCell.transform);
        TargetCell.objectinThisGridSpace = piece;
        MoveRange.Clear();
        KillScript PieceRefernce = piece.GetComponent<KillScript>();
        PieceRefernce.KillCheck();

        if (PieceRefernce.pieceTeam == GameManager.Team.Black)
        {
            //Debug.Log("checking encirclement");
            //Debug.Log("Encirclement is " + CheckUnbrokenCircle());
            if (CheckUnbrokenCircle())
            {
                GameManager.Instance.ChangeState(GameState.BlackWin);
            }
        }

        CheckWhiteWin(TargetCell, PieceRefernce);
        if (PieceRefernce.pieceTeam==GameManager.Team.White)
        {
            
            if (Exitfort()==true)
            { 
                GameManager.Instance.ChangeState(GameState.WhiteWin);
            }
           
           
        }
        PreviousCell.objectinThisGridSpace = null;
        InterActionPiece = null;
        GameManager.Instance.ChangeTurn();
    }
    private IEnumerator MoveGamePieceSmoothly(GameObject piece, Vector3 targetPosition, GameObject target)
    {
        var audioClip = piece.GetComponent<AudioSource>();
        Vector3 starPosition = piece.transform.position;
        float elapsedTime = 0f;
        float Duration = audioClip.clip.length;
        audioClip.pitch = Random.Range(0.6f, 0.8f);
        audioClip.Play();
        while (elapsedTime<Duration)
        {
            piece.transform.position = Vector3.Lerp(starPosition, targetPosition, elapsedTime / Duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        piece.transform.position=targetPosition;
        CompleteMove(piece, target);
    } 
    
    private void CheckWhiteWin(GridCell cell, KillScript team)
    {
        if (cell.isGoal && team.IsKing)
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
        checkDirection(piecePosition, 1, 0, true, 1); // Right
        checkDirection(piecePosition, -1, 0, true, 1); // Left
        checkDirection(piecePosition, 0, 1, true, 1); // Up
        checkDirection(piecePosition, 0, -1, true, 1); // Down
    }

    private void checkDirection(Vector2Int startPos, int XDir, int YDir, bool highlight, int list)
    {
        int x = startPos.x + XDir;
        int y = startPos.y + YDir;

        while (x >= 0 && x < 11 && y >= 0 && y < 11)
        {
            GameObject targetTile = gridScript.gameGrid[x, y];
            if (!targetTile.GetComponent<GridCell>().Walkable())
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
            if (highlight)
            {
                targetTile.GetComponent<GridCell>().set_move_highlight();
            }

            switch (list)
            {
                case 1:
                    MoveRange.Add(targetTile);
                    break;
                case 2:
                    MoveRange2.Add(targetTile);
                    break;
                case 3:
                    MoveRange3.Add(targetTile);
                    break;
            }

            x += XDir;
            y += YDir;
        }
    }



    private bool CheckUnbrokenCircle()
    {
        HashSet<GameObject> visited = new HashSet<GameObject>();
        Queue<GameObject> queue = new Queue<GameObject>();


        List<GameObject> whitePieces = new List<GameObject>();
        foreach (var piece in GameManager.Instance.PieceList)
        {
            if (piece.Piece.GetComponent<KillScript>().pieceTeam == GameManager.Team.White)
            {
                whitePieces.Add(piece.Piece);
            }
        }


        foreach (GameObject whitePiece in whitePieces)
        {
            if (CanReachBoardEdge(whitePiece))
            {
                MoveRange.Clear();
                return false;
            }
        }


        return true;
    }

    private bool Exitfort()
    {
        GameObject king = null;
        foreach (TaflPiece gamePiece in GameManager.Instance.PieceList)
        {
            if (gamePiece.type == "King")
            {
                king = gamePiece.Piece;
                break;
            }
        }
        GridCell kingCell = king.GetComponentInParent<GridCell>();
        Vector2Int kingPosition = kingCell.GetPosition();
        if (kingPosition.x != 0 && kingPosition.x != 10 && kingPosition.y != 0 && kingPosition.y != 10)
        {
            return false;
        }

        
        List<GameObject> blackPieces = new List<GameObject>();
        foreach (TaflPiece gamePiece in GameManager.Instance.PieceList)
        {
            if (gamePiece.Piece.GetComponent<KillScript>().pieceTeam == GameManager.Team.Black)
            {
                blackPieces.Add(gamePiece.Piece);
            }
        }

        List<Vector2Int> kingmoves = new List<Vector2Int>();
        checkDirection(kingPosition, 1, 0, false, 1);
        checkDirection(kingPosition, -1, 0, false, 1);
        checkDirection(kingPosition, 0, 1, false, 1);
        checkDirection(kingPosition, 0, -1, false, 1);
        
        foreach (var tile in MoveRange)
        {
           kingmoves.Add(tile.GetComponent<GridCell>().GetPosition());
        }

        if (!kingmoves.Any())
        { return false;}

        
        foreach (var blackPiece in blackPieces)
        {
            GridCell pieceCell = blackPiece.GetComponentInParent<GridCell>();
            Vector2Int piecePosition = pieceCell.GetPosition();
            
            MoveRange.Clear();
            MoveRange2.Clear();
            MoveRange3.Clear();
            
            checkDirection(piecePosition, 1, 0, false, 1);
            checkDirection(piecePosition, -1, 0, false, 1);
            checkDirection(piecePosition, 0, 1, false, 1);
            checkDirection(piecePosition, 0, -1, false, 1);

            foreach (var move in MoveRange)
            {
                GridCell moveCell = move.GetComponent<GridCell>();
                Vector2Int movePos = moveCell.GetPosition();
                if (kingmoves.Contains(movePos))
                    return false;
                
                checkDirection(piecePosition, 1, 0, false, 2);
                checkDirection(piecePosition, -1, 0, false, 2);
                checkDirection(piecePosition, 0, 1, false, 2);
                checkDirection(piecePosition, 0, -1, false, 2);
                foreach (var move2 in MoveRange2)
                {
                    GridCell moveCell2 = move.GetComponent<GridCell>();
                    Vector2Int movePos2 = moveCell2.GetPosition();
                    if (kingmoves.Contains(movePos2))
                        return false;
                }
                        
            }
        }
        return true;
    }
    
    private bool CanReachBoardEdge(GameObject piece)
    {
        GridCell currentCell = piece.GetComponentInParent<GridCell>();
        if (currentCell == null) return false;
        Vector2Int piecePosition = currentCell.GetPosition();

        // Check if already on the edge
        if (piecePosition.x == 0 || piecePosition.x == 10 || piecePosition.y == 0 || piecePosition.y == 10)
            return true;

        // Clear MoveRange before checking movement
        MoveRange.Clear();


        checkDirection(piecePosition, 1, 0, false, 1);
        checkDirection(piecePosition, -1, 0, false, 1);
        checkDirection(piecePosition, 0, 1, false, 1);
        checkDirection(piecePosition, 0, -1, false, 1);

        // Check if any move reaches the board edge
        foreach (var move in MoveRange)
        {
            GridCell moveCell = move.GetComponent<GridCell>();
            Vector2Int movePos = moveCell.GetPosition();
            if (movePos.x == 0 || movePos.x == 10 || movePos.y == 0 || movePos.y == 10)
                return true;
            MoveRange2.Clear();
            checkDirection(movePos, 1, 0, false, 2);
            checkDirection(movePos, -1, 0, false, 2);
            checkDirection(movePos, 0, 1, false, 2);
            checkDirection(movePos, 0, -1, false, 2);

            foreach (var nextMove in MoveRange2)
            {
                GridCell nextMoveCell = nextMove.GetComponent<GridCell>();
                Vector2Int nextMovePos = nextMoveCell.GetPosition();
                if (nextMovePos.x == 0 || nextMovePos.x == 10 || nextMovePos.y == 0 || nextMovePos.y == 10)
                    return true;
                MoveRange3.Clear();
                checkDirection(movePos, 1, 0, false, 3);
                checkDirection(movePos, -1, 0, false, 3);
                checkDirection(movePos, 0, 1, false, 3);
                checkDirection(movePos, 0, -1, false, 3);

                foreach (var nextmove2 in MoveRange3)
                {
                    GridCell moveCell2 = nextmove2.GetComponent<GridCell>();
                    Vector2Int movePos2 = moveCell2.GetPosition();
                    if (movePos2.x == 0 || movePos2.x == 10 || movePos2.y == 0 || movePos2.y == 10)
                        return true;
                }
            }
        }

        return false;
    }
}