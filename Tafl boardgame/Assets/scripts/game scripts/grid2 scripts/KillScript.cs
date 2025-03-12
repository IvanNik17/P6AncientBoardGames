using System.Collections.Generic;
using UnityEngine;

public class KillScript : MonoBehaviour
{
   //public enum Team {White, Black}

   public bool IsKing = false;
   
   private List<GameObject> shieldList=new List<GameObject>();
   private List<GameObject> FlankingList= new List<GameObject>();
   public GameManager.Team pieceTeam;

    
   
   [SerializeField]private GridCell currentCell;


  
   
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
                  if (adjacentKillScript != null && adjacentKillScript.pieceTeam != pieceTeam && !adjacentKillScript.IsKing)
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

                           if (oppositeKillScript.pieceTeam!=pieceTeam)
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
            if (adjacentPiece!=null)
            {
               if (adjacentPiece.GetComponent<KillScript>().pieceTeam==GameManager.Team.Black)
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
         //List<GameObject> FlankingList= new List<GameObject>();
         

         int x = pos.x - directions.x;
         int y = pos.y - directions.y;
         while (IsValidGridPos(x,y))
         {
            GameObject piece = GridScript.instance.GetPieceAt(x, y);
            if(piece==null)break;
            KillScript pieceScript = piece.GetComponent<KillScript>();
            if(pieceScript.pieceTeam==pieceTeam) break;
            if(pieceScript.pieceTeam!=pieceTeam&pieceScript.IsKing) break;
            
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

         if (IsValidGridPos(x,y))
         {
            bool destroy = false;
            GridCell OppositeCell = GridScript.instance.GetGridPosition(x, y);
            GameObject ShieldFlank = GridScript.instance.GetPieceAt(x, y);
            if (ShieldFlank != null)
            { if (ShieldFlank.GetComponent<KillScript>().pieceTeam == pieceTeam) { destroy = true; } }
            if (OppositeCell.isKingOnly) { destroy = true; }
            if (destroy==true)
            {
               if (shieldList.Count==FlankingList.Count)
               {
                  foreach (var piece in shieldList)
                  {
                     Vector2Int cordinates=piece.GetComponentInParent<GridCell>().GetPosition();
                     GameManager.Instance.RegisterKill(piece, cordinates.x, cordinates.y);
                     removePiece(piece);
                     Destroy(piece);
                  }
               }
            }
         }
         
      }
    
      
   }
  
   private bool IsValidGridPos(int x, int y)
   {
      return x>= 0 && x < 11 && y >= 0 && y < 11;
   }
  
   
   private void removePiece(GameObject piece)
   {
      GameManager.Instance.PieceList.RemoveAll(GamePiece => GamePiece.Piece == piece);
   }
   
}
