using System;
using UnityEngine;

public class gridtest : MonoBehaviour
{

public GameObject cube, bloackPrefab;
public Grid grid;
public GridTestInput gridInput;

    // Update is called once per frame
    void Update()
    {
        Vector3 selectedPosition = gridInput.GetSelectedMapPosition();
        Vector3Int cellPosition = grid.WorldToCell(selectedPosition);
        cube.transform.position = grid.GetCellCenterWorld(cellPosition);

        if (gridInput.GetPlacementInput()) Instantiate(bloackPrefab, cube.transform.position, Quaternion.identity);
    }

    
}
