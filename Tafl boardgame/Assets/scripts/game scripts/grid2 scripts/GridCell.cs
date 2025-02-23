using System;
using UnityEngine;

public class GridCell : MonoBehaviour
{
    public GameObject highlight;
    public GameObject move_highligt;
    protected int posX;
    protected int posY;

    public bool Is_corner;
    public bool with_in_reach;
    //saves a reference to the gameobject that gets placed on this cell
    public GameObject objectinThisGridSpace = null;
    
    public bool Walkable()
    {
        return objectinThisGridSpace==null;
    }
    public void SetObjectInThisSpace(GameObject Object)
    {
        objectinThisGridSpace = Object;
        Object.transform.parent = this.transform;
    }
    public void set_move_highlight()
    {
        move_highligt.SetActive(true);
        with_in_reach = true;
        SpriteRenderer spriteRenderer = move_highligt.GetComponent<SpriteRenderer>();
        spriteRenderer.color = Color.green;
        
    }


    public void unset_move_highlight()
    {
        move_highligt.SetActive(false);
        with_in_reach = false;
    }
    
    public void setPosition(int x, int y)
    {
        posX = x;
        posY = y;
    }
    
    public Vector2Int GetPosition()
    {
        return new Vector2Int(posX, posY);
    }
    
    private void OnTriggerEnter(Collider collision)
    {
        collision.transform.parent = this.transform;
        objectinThisGridSpace = collision.gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
        objectinThisGridSpace = null;
    }

    private void OnMouseEnter()
    {
        highlight.SetActive(true);
    }
    
    private void OnMouseExit()
    {
        highlight.SetActive(false);
    }

}
