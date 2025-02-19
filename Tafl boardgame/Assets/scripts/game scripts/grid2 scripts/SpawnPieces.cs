using UnityEngine;
using System.Collections.Generic;

[System.Serializable] 
public class Spawn
{
  public enum PieceType {Black, White, King}
  public PieceType pieceType;
  public int x, y;
}

public class SpawnPieces : MonoBehaviour
{
  public GameObject blackPiece, whitePiece, kingPiece;

  public List<Spawn> SpawnList;

  public void RunSpawn()
  {
    foreach (var Spawn in SpawnList)
    {
      GameObject selectedPiece = GetPeiceByType(Spawn.pieceType);
      GameManager.Instance.gridScript.PlaceGamePiece(Spawn.x-1,Spawn.y-1,selectedPiece, Spawn.pieceType.ToString());
    }
  }


  private GameObject GetPeiceByType(Spawn.PieceType type)
  {
    switch (type)
    {
      case Spawn.PieceType.Black: return blackPiece;
      case Spawn.PieceType.White: return whitePiece;
      case Spawn.PieceType.King: return kingPiece;
      default: return null;
    }
  }
}
