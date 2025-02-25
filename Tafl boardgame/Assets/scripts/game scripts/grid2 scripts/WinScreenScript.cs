using System;
using UnityEngine;

public class WinScreenScript : MonoBehaviour
{
    public void Reset()
    {
        GameManager.Instance.ChangeState(GameState.BoardRest);
    }
}
