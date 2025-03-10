using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using LLMUnity;
using Random = UnityEngine.Random;

public class AIBot : MonoBehaviour
{
    public LLMCharacter llmCharacter;
    public string AiResponse;
    [SerializeField] private UIManager _uiManager;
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
        _uiManager.ActivateLoadingText(true);
        string nameOfSpeaker = _people[Random.Range(0, _people.Length)];
        string message = $"{turnColor}'s turn: {moveDescription}{killDescription}. Comment as {nameOfSpeaker}.";
        Debug.Log("Message: " + message);
        _ = llmCharacter.Chat(message, HandleReply, ReplyCompleted);
    }

    void HandleReply(string reply)
    {
        Debug.Log($"AI Commentary:\n{reply}");
        AiResponse = reply;
    }

    void ReplyCompleted()
    {
        Debug.Log("The AI replied.");
        Dictionary<string, string> responses = ParseResponses(AiResponse);
        _uiManager.ActivateLoadingText(false);

        foreach (var response in responses)
        {
            _uiManager.SpawnAiTextBubbles(response.Key, response.Value, -200, 360, 1);
        }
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
