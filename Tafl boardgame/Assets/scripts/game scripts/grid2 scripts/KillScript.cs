using UnityEngine;

public class KillScript : MonoBehaviour
{
   public enum Team {White, Black}

   public bool IsKing = false;
   
   public Team pieceTeam;

   
   
   [SerializeField]private GridCell currentCell;


   public void CheckForValidKill()
   {
      currentCell=GetComponentInParent<GridCell>();
      Vector2Int pos = currentCell.GetPosition();
      int[][] directions =
      {
        new []{ 1, 0 }, new []{ -1, 0 }, new []{ 0, 1 }, new []{ 0, -1 }, 
        new []{ 1, 1 }, new []{ -1, -1 }, new []{ 1, -1 }, new []{ -1, 1 }
      };

      Debug.Log("this piece is checking if it can kill something");
      foreach (var dir in directions)
      {
         int x = pos.x + dir[0];
         int y = pos.y + dir[1];
         GameObject adjacentPiece = GridScript.instance.GetPieceAt(x, y);
         if (adjacentPiece != null)
         {
            KillScript killScript = adjacentPiece.GetComponent<KillScript>();
            if (killScript != null)
            {
               //Debug.Log("This piece is part of the "+ killScript.pieceTeam + " team");
               killScript.KillCheck();
               
            }
         }
      }

   }
   
   public void KillCheck()
   {
      Debug.Log("CheckIfFlanked returns "+ CheckIfFlanked());
      //Debug.Log("Checking if this should be killed");
      if (IsKing==false && CheckIfFlanked()==true)
      {
         Debug.Log("this piece should die");
         Destroy(this.gameObject);
      }
   }
   
   private bool CheckIfFlanked()
   {
      currentCell = GetComponentInParent<GridCell>();
      
      Vector2Int pos = currentCell.GetPosition();
      return CheckPositions(pos, 1, 0) ||
             CheckPositions(pos, 0, 1) ||
             CheckPositions(pos, 1, 1) ||
             CheckPositions(pos, -1,1);
   }
   
   private bool CheckPositions(Vector2Int startPos, int xDir, int yDir)
   {
      int x1 = startPos.x + xDir;
      int y1 = startPos.y + yDir;
      int x2 = startPos.x - xDir;
      int y2 = startPos.y - yDir;

      if (IsValidGridPos(x1, y1) && IsValidGridPos(x2, y2))
      {
         GameObject piece1 = GridScript.instance.GetPieceAt(x1, y1);
         GameObject piece2 = GridScript.instance.GetPieceAt(x2, y2);

         if (piece1 != null && piece2 != null)
         {
            KillScript P1 = piece1.GetComponent<KillScript>();
            KillScript P2 = piece2.GetComponent<KillScript>();

            return (P1 != null && P2 != null && P1.pieceTeam != pieceTeam && P2.pieceTeam != pieceTeam);
         }
      }

      return false;
   }
   
   //this prevents the script from checking outside the grid when on the edge of 
   //the grid
   private bool IsValidGridPos(int x, int y)
   {
      return x>= 0 && x < 11 && y >= 0 && y < 11;
   }
  
}
