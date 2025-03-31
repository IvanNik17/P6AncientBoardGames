using UnityEngine;

public class ToggleLLM : MonoBehaviour
{


    public void toggleLLM()
    {
        if (GameManager.Instance.UseLLM)
        {
            GameManager.Instance.UseLLM = false;
        }
        else
        {
            GameManager.Instance.UseLLM = true;
        }
    }
}
