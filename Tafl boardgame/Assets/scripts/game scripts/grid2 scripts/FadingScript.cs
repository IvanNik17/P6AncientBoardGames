using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FadingScript : MonoBehaviour
{
    public TextMeshProUGUI _name;
    public TextMeshProUGUI _dialogue;
    [SerializeField] private Image _image;
    public Image _characterImage;
    private UiManager _uiManager;
    [SerializeField] private float _fadeSpeed = 1f;
    [SerializeField] private float _timer = 30f;  // Timer to wait before starting fade-out
    public bool WritingResponse;
    private bool isFadingOut = false;
    private float elapsedTime = 0f;

    void Awake()
    {
        _uiManager = GameObject.Find("Canvas").GetComponent<UiManager>();
        _dialogue.text = $"{_name.text} is responding!";
        WritingResponse = true;
    }

    void Update()
    {
        // Increment elapsed time
        if (!isFadingOut && !WritingResponse)
        {
            elapsedTime += Time.deltaTime;
        }

        // If time has passed, start fading out
        if (elapsedTime >= _timer && !isFadingOut)
        {
            StartFadeOut();  // Start fading out
        }

        // If it's fading out, apply the fade-out effect
        if (isFadingOut)
        {
            FadeOut();
        }
    }

    public void StartFadeOut()
    {
        isFadingOut = true;  // Begin fading out
    }

    public void FadeOut()
    {
        float fadeAmount = Time.deltaTime * _fadeSpeed;

        // Get current colors
        Color nameColor = _name.color;
        Color dialogueColor = _dialogue.color;
        Color imageColor = _image.color;
        Color characterImageColor = _characterImage.color;

        // Decrease alpha values
        nameColor.a -= fadeAmount;
        dialogueColor.a -= fadeAmount;
        imageColor.a -= fadeAmount;
        characterImageColor.a -= fadeAmount;

        // Apply new colors
        _name.color = nameColor;
        _dialogue.color = dialogueColor;
        _image.color = imageColor;
        _characterImage.color = characterImageColor;

        // Destroy when completely transparent
        if (nameColor.a <= 0 && dialogueColor.a <= 0 && imageColor.a <= 0)
        {
            _uiManager.RemoveFadedBubble(gameObject);
            Destroy(gameObject);
        }
    }
}
