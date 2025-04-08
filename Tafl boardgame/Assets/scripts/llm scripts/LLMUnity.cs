using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using LLMUnity;
using Random = UnityEngine.Random;

public class AIBot : MonoBehaviour
{
    public LLMCharacter llmCharacter;
    public string AiResponse;
    [SerializeField] private UiManager _uiManager;
    [SerializeField] private string[] _people;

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

        _ =llmCharacter.Warmup(WarmupCompleted);
    }

    void WarmupCompleted()
    {
        print("AI Prompt initialized");
    }

    public void GenerateCommentary(string moveDescription, string turnColor, string killDescription = "")
    {
        string nameOfSpeaker = _people[Random.Range(0, _people.Length)];
        string message = $"{turnColor}'s turn: {moveDescription}{killDescription}. Respond in character as {nameOfSpeaker} with a single block of spoken dialogue (multiple lines allowed). " +
                         $"Do not include narration, do not include the speaker’s name, and do not include dialogue from any other character. Only write what {nameOfSpeaker} says.";





        // Get the reference to the FadingScript created for this bubble
        FadingScript targetBubble = _uiManager.SpawnAiTextBubbles(nameOfSpeaker);

        Debug.Log("Message: " + message);

        // Closure captures the specific bubble
        _ = llmCharacter.Chat(message, (string reply) =>
        {
            Debug.Log($"AI Commentary:\n{reply}");
            _uiManager.UpdateDialogText(reply, targetBubble); // Pass specific bubble
        }, ReplyCompleted);
    }

    void HandleReply(string reply, FadingScript bubble)
    {
        
        Debug.Log($"AI Commentary:\n{reply}");
        _uiManager.UpdateDialogText(reply, bubble);
    }

    void ReplyCompleted()
    {
        _uiManager.DoneWriting = true;
    }
    
    static Dictionary<string, string> ParseResponses(string text)
    {
        Dictionary<string, string> parsedResponses = new Dictionary<string, string>();
        
        // Regular expression to match "Name: Message"
        string pattern = @"(\w+):\s(.+?)(?=\n\w+:|$)";

        MatchCollection matches = Regex.Matches(text, pattern, RegexOptions.Singleline);

        foreach (Match match in matches)
        {
            string name = match.Groups[1].Value;
            string message = match.Groups[2].Value.Trim();

            parsedResponses[name] = message;
        }
        return parsedResponses;
    }
}
