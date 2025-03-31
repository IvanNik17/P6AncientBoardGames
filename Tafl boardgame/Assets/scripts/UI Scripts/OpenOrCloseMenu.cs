using UnityEngine;
using UnityEngine.Serialization;

public class OpenOrCloseMenu : MonoBehaviour
{
    [SerializeField] private GameObject uiElement;


    public void toggle()
    {
        if (uiElement.gameObject.activeSelf)
        {
            uiElement.gameObject.SetActive(false);
        }
        else
        {
            uiElement.SetActive(true);
        }
    }

}
