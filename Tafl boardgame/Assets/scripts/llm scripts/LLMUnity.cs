using UnityEngine;
using LLMUnity;

public class AIBot : MonoBehaviour
{
    public LLMCharacter llmCharacter;
    public LLM llmUnity;

    public static AIBot Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GenerateCommentary(string boardStateBefore, string boardStateAfter, string turnNumber)
    {
        Debug.Log("Message recieved! Processing!");
        string message = $"{turnNumber}'s turn: The hnefatafl board changed from:\n{boardStateBefore}\nto:\n{boardStateAfter}.\n" +
                         $"Comment as three different players analyzing this move, including strategic thoughts and possible next steps.";
        Debug.Log("Message: " + message);
        _ = llmCharacter.Chat(message, HandleReply, ReplyCompleted);
    }

    void HandleReply(string reply)
    {
        Debug.Log($"AI Commentary:\n{reply}");
    }

    void ReplyCompleted()
    {
        Debug.Log("The AI replied.");
    }
}
