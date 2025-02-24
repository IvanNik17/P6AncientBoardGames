using UnityEngine;
using LLMUnity;
using NotImplementedException = System.NotImplementedException;

public class AIBot : MonoBehaviour
{
    public LLMCharacter llmCharacter;
    public LLM llmUnity;

    private void Start()
    {
        Game();
    }

    void HandleReply(string reply)
    {
        Debug.Log(reply);
    }

    void Game()
    {
        string message = "Player made a risky move to take one of the opponents pieces, reply as 3 peoples possible comments";
        _ = llmCharacter.Chat(message, HandleReply, ReplyCompleted);
    }

    void ReplyCompleted()
    {
        Debug.Log("The AI replied");
    }
}
