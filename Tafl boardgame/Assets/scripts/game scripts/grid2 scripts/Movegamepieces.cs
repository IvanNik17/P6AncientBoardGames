using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movegamepieces : MonoBehaviour
{
    public InputAction  InteractAction;
    [SerializeField] private GameObject InterActionPiece;
    private List<GameObject> MoveRange=new List<GameObject>();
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
            if (InterActionPiece == null)
            {
                if (hit.collider.CompareTag("Piece"))
                {
                    Debug.Log(hit.collider.gameObject.name);
                    InterActionPiece = hit.collider.gameObject;
                    HighlightMoveRange();
                }
            }

            if (InterActionPiece != null)
            {
                GameObject clickedObject = hit.collider.gameObject;
                if (MoveRange.Contains(clickedObject))
                {
                    InterActionPiece.transform.position = clickedObject.transform.position;
                    RemoveHighlight();
                    GridCell TargetCell = clickedObject.GetComponent<GridCell>();
                    UpdatePosition(InterActionPiece,TargetCell.GetPosition());

                    InterActionPiece = null;
                    MoveRange.Clear();

                }
            }
         
        }
    }

    private void UpdatePosition(GameObject piece, Vector2Int newPos)
    {
        foreach (TaflPiece GamePiece in GameManager.Instance.PieceList)
        {
            if (GamePiece.Piece == piece)
            {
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
        MoveRange.Clear();
        if (InterActionPiece.transform != null)
        {
            Collider[] colliders = Physics.OverlapSphere(InterActionPiece.transform.position, 1f);
            foreach (Collider collider in colliders)
            {
                GameObject obj = collider.gameObject;
                if (obj.GetComponent<GridCell>() != null)
                {
                    obj.GetComponent<GridCell>().set_move_highlight();
                    MoveRange.Add(obj);
                    Debug.Log("Added to MoveRange: " + obj.name);
                }
            }
        }
    }
}
