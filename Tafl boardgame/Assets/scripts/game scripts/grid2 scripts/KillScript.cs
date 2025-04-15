using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class KillScript : MonoBehaviour
{
   //public enum Team {White, Black}

   public bool IsKing = false;

   private List<GameObject> shieldList = new List<GameObject>();
   private List<GameObject> FlankingList = new List<GameObject>();
   public GameManager.Team pieceTeam;



   [SerializeField] private GridCell currentCell;




   public void KillCheck()
   {
      //Debug.Log("Checking if this should be killed");

      currentCell = GetComponentInParent<GridCell>();
      Vector2Int pos = currentCell.GetPosition();

      int[][] directions =
      {
         new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }
      };
      foreach (var dir in directions)
      {
         int x = pos.x + dir[0];
         int y = pos.y + dir[1];
         if (IsValidGridPos(x, y))
         {
            GameObject adjacentPiece = GridScript.instance.GetPieceAt(x, y);

            if (adjacentPiece != null)
            {
               KillScript adjacentKillScript = adjacentPiece.GetComponent<KillScript>();
               if (adjacentKillScript != null && adjacentKillScript.pieceTeam != pieceTeam &&
                   !adjacentKillScript.IsKing)
               {
                  Vector2Int TargetPos = adjacentPiece.GetComponentInParent<GridCell>().GetPosition();
                  int oppositeX = TargetPos.x + dir[0];
                  int oppositeY = TargetPos.y + dir[1];

                  if (IsValidGridPos(oppositeX, oppositeY))
                  {
                     GameObject oppositePiece = GridScript.instance.GetPieceAt(oppositeX, oppositeY);

                     if (oppositePiece != null)
                     {
                        KillScript oppositeKillScript = oppositePiece.GetComponent<KillScript>();
                        if (oppositeKillScript.pieceTeam == pieceTeam)
                        {
                           GameManager.Instance.RegisterKill(adjacentPiece, x, y);
                           removePiece(adjacentPiece);
                           Destroy(adjacentPiece);
                        }

                        if (oppositeKillScript.pieceTeam != pieceTeam)
                        {
                           shieldwall(adjacentPiece, oppositePiece);
                        }
                     }

                     if (GridScript.instance.GetGridPosition(oppositeX, oppositeY).isKingOnly)
                     {
                        if (pieceTeam == GameManager.Team.White || GridScript.instance
                               .GetGridPosition(oppositeX, oppositeY).objectinThisGridSpace == null)
                        {
                           removePiece(adjacentPiece);
                           Destroy(adjacentPiece);
                        }

                     }
                  }
                  //if(IsKing){}
                  else if(!IsValidGridPos(oppositeX,oppositeY))
                  {
                     checkAdjecentPieces(adjacentPiece);
                  }

               }

               if (adjacentKillScript != null && adjacentKillScript.pieceTeam != pieceTeam &&
                   adjacentKillScript.IsKing)
               {
                  BlackWinCheck(adjacentPiece);
               }
            }
         }

      }

   }




   public void BlackWinCheck(GameObject KingPiece)
   {
      GridCell KingCell = KingPiece.GetComponentInParent<GridCell>();
      Vector2Int KingPos = KingCell.GetPosition();
      int[][] directions =
      {
         new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }
      };
      int BlackPiecesAroundKing = 0;
      foreach (var dir in directions)
      {
         int x = KingPos.x + dir[0];
         int y = KingPos.y + dir[1];
         if (IsValidGridPos(x, y))
         {
            if (GridScript.instance.GetGridPosition(x, y).isKingOnly)
            {
               BlackPiecesAroundKing++;
            }

            GameObject adjacentPiece = GridScript.instance.GetPieceAt(x, y);
            if (adjacentPiece != null)
            {
               if (adjacentPiece.GetComponent<KillScript>().pieceTeam == GameManager.Team.Black)
               {
                  BlackPiecesAroundKing++;
               }
            }
         }



      }

      if (BlackPiecesAroundKing == 4)
      {
         GameManager.Instance.ChangeState(GameState.BlackWin);
      }
   }



   
   private void shieldwall(GameObject shieldWallPiece1, GameObject shieldWallPiece2)
   {
      Debug.Log("Checking for shield wall capture "+shieldWallPiece1.gameObject.name+" "+shieldWallPiece2.gameObject.name);
      currentCell = GetComponentInParent<GridCell>();
      Vector2Int pos = currentCell.GetPosition();

      
      //List<GameObject> shieldList=new List<GameObject>();
      shieldList.Clear();
      FlankingList.Clear();
      Vector2Int Cell1Pos = shieldWallPiece1.GetComponentInParent<GridCell>().GetPosition();
      Vector2Int Cell2pos = shieldWallPiece2.GetComponentInParent<GridCell>().GetPosition();
      if (GridScript.instance.isEdge(Cell1Pos.x, Cell1Pos.y) & GridScript.instance.isEdge(Cell2pos.x, Cell2pos.y))
      {
         //shieldList.Add(shieldWallPiece1);
         //shieldList.Add(shieldWallPiece2);
         Vector2Int directions = Cell1Pos - Cell2pos;
         Vector2Int directions2 = Cell2pos - Cell1Pos;
         //List<GameObject> FlankingList= new List<GameObject>();


         int x = Cell1Pos.x - directions.x;
         int y = Cell1Pos.y - directions.y;

         


         Vector2Int startOfFlank= checkFlanking(x, y, directions);
         Vector2Int endOfFlank  = checkFlanking(Cell1Pos.x, Cell1Pos.y, directions2);
      
         
         if (IsValidGridPos(startOfFlank.x, startOfFlank.y) && IsValidGridPos(endOfFlank.x,endOfFlank.y))
         {
            bool destroy = false;
            bool destroy2 = false;
            GridCell OppositeCell = GridScript.instance.GetGridPosition(endOfFlank.x, endOfFlank.y);
            GridCell StartingCell = GridScript.instance.GetGridPosition(startOfFlank.x,startOfFlank.y);
            GameObject ShieldFlank = GridScript.instance.GetPieceAt(startOfFlank.x, startOfFlank.y);
            GameObject shieldFlank2 = GridScript.instance.GetPieceAt(endOfFlank.x, endOfFlank.y);
            if (ShieldFlank != null)
            {
               if (ShieldFlank.GetComponent<KillScript>().pieceTeam == pieceTeam)
               {
                  destroy = true;
               }
            }

            if (shieldFlank2 != null)
            {
               if (shieldFlank2.GetComponent<KillScript>().pieceTeam == pieceTeam)
               {
                  destroy2 = true;
               }
            }

            if (OppositeCell.isKingOnly)
            {
               destroy = true;
            }

            if (StartingCell.isKingOnly)
            {
               destroy2 = true;
            }

            if (destroy == true &&destroy2==true)
            {
               Debug.Log("flanking="+FlankingList.Count+" shieldwall="+shieldList.Count);
               if (shieldList.Count == FlankingList.Count)
               {
                  foreach (var piece in shieldList)
                  {
                     Vector2Int cordinates = piece.GetComponentInParent<GridCell>().GetPosition();
                     GameManager.Instance.RegisterKill(piece, cordinates.x, cordinates.y);
                     removePiece(piece);
                     Destroy(piece);
                  }
               }
            }
         }

      }


   }

   private Vector2Int checkFlanking(int x, int y, Vector2Int directions)
   {
    
      
      while (IsValidGridPos(x, y))
      {
         
         GameObject piece = GridScript.instance.GetPieceAt(x, y);
         if (piece == null) break;
         KillScript pieceScript = piece.GetComponent<KillScript>();
         if (pieceScript.pieceTeam == pieceTeam) break;
         if (pieceScript.pieceTeam != pieceTeam & pieceScript.IsKing) break;

         int[] modifiers = { -1, 1 };
         foreach (int mod in modifiers)
         {
            GameObject flank = GridScript.instance.GetPieceAt(x + mod * directions.y, y + mod * directions.x);
            if (flank != null && flank.GetComponent<KillScript>().pieceTeam == pieceTeam)
            {
               FlankingList.Add(flank);
            }
         }

         shieldList.Add(piece);
         x -= directions.x;
         y -= directions.y;
      }

      return new Vector2Int(x,y);
   }
   
   private bool IsValidGridPos(int x, int y)
   {
      return x >= 0 && x < 11 && y >= 0 && y < 11;
   }


   private void removePiece(GameObject piece)
   {
      GameManager.Instance.PieceList.RemoveAll(GamePiece => GamePiece.Piece == piece);
   }

   private void checkAdjecentPieces(GameObject targetPiece)
   {
      
    GridCell targetPieceCell = targetPiece.gameObject.GetComponentInParent<GridCell>();
    Vector2Int pos = targetPieceCell.GetPosition();
    KillScript targetScript = targetPiece.GetComponent<KillScript>();
    int[][] directions =
    {
       new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }
    };
    foreach (var dir in directions)
    {
       int x = pos.x + dir[0];
       int y = pos.y + dir[1];
       if (IsValidGridPos(x, y))
       {
          GameObject adjacentPiece = GridScript.instance.GetPieceAt(x, y);

          if (adjacentPiece != null)
          {
             KillScript adjacentKillScript = adjacentPiece.GetComponent<KillScript>();
             if (adjacentKillScript != null && adjacentKillScript.pieceTeam == targetScript.pieceTeam &&
                 !adjacentKillScript.IsKing)
             {
                shieldwall(targetPiece, adjacentPiece);
                Debug.Log(targetPiece.gameObject.name+adjacentPiece.gameObject.name);
                break;
             }
          }
       }
    }

   }







}
