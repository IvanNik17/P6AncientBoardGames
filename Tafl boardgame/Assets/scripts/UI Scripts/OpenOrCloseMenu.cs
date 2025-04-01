using UnityEngine;
using UnityEngine.Serialization;

public class OpenOrCloseMenu : MonoBehaviour
{
    [SerializeField] private GameObject uiElement;


    public void toggle()
    {
        uiElement.gameObject.SetActive(!uiElement.gameObject.activeSelf);
       
    }

}
