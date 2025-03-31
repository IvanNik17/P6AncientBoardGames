using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FadingScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private TextMeshProUGUI _dialogue;
    [SerializeField] private RawImage _image;
    [SerializeField] private Image _characterImage;
    private UiManager _uiManager;
    [SerializeField] private float _fadeSpeed = 1f;
    [SerializeField] private float _timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _uiManager = GameObject.Find("Canvas").GetComponent<UiManager>();
    }

    // Update is called once per frame
    void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0)
        {
            FadeOut();
        }
    }
    
    private void FadeOut()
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
            Destroy(gameObject);
        }
    }
}
