using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;


[Serializable]
public class Tutorial
{
    public Sprite Tutorial_Image;
    public string Tutorial_text;
}

public class TutorialScript : MonoBehaviour
{
    private int CurrentPage = 0;
    public Image Tutorial_illustration;
    [SerializeField] private TextMeshProUGUI Tutorial_TextMesh;
    private bool TutorialOn = false;
    [SerializeField] private List<Tutorial> TutorialPages = new List<Tutorial>();
    [SerializeField] private GameObject PreviousPageButton;
    [SerializeField] private GameObject NextPageButton;
    [SerializeField] private GameObject TextBackground;
    [SerializeField] private GameObject BackGround;
    [SerializeField] private TextMeshProUGUI buttonRefernce;
    [SerializeField] private AudioSource _pageFlip;
    
    private void Awake()
    {
        TutorialButton();
    }

    private void LoadPage()
    {
        Tutorial_illustration.sprite = TutorialPages[CurrentPage].Tutorial_Image;
        Tutorial_TextMesh.text = TutorialPages[CurrentPage].Tutorial_text;
    }

    public void TutorialButton()
    {
        _pageFlip.pitch = Random.Range(0.9f, 1.1f);
        _pageFlip.Play();
        CurrentPage = 0;
        if (!TutorialOn)
        {
            LoadPage();
            buttonRefernce.text = "Close";
            PreviousPageButton.SetActive(false);
            NextPageButton.SetActive(true);
            Tutorial_illustration.gameObject.SetActive(true);
            Tutorial_TextMesh.gameObject.SetActive(true);
            TextBackground.gameObject.SetActive(true);
            BackGround.gameObject.SetActive(true);
            TutorialOn = true;
        }
        else
        {
            PreviousPageButton.SetActive(false);
            NextPageButton.SetActive(false);
            buttonRefernce.text = "Tutorial";
            Tutorial_illustration.gameObject.SetActive(false);
            Tutorial_TextMesh.gameObject.SetActive(false);
            TextBackground.gameObject.SetActive(false);
            BackGround.gameObject.SetActive(false);
            TutorialOn = false;
        }
    }

    public void NextPage()
    {
        _pageFlip.pitch = Random.Range(0.9f, 1.1f);
        _pageFlip.Play();
        if (CurrentPage == TutorialPages.Count - 1)
        {
            TutorialButton();
        }

        if (TutorialOn)
        {
            CurrentPage++;
            PreviousPageButton.SetActive(true);
            LoadPage();
        }
        
    }

    public void PreviousPage()
    {
        _pageFlip.pitch = Random.Range(0.9f, 1.1f);
        _pageFlip.Play();
        CurrentPage--;
        if (CurrentPage == 0)
        {
            PreviousPageButton.gameObject.SetActive(false);
        }
        LoadPage();
    } 
    
    

}
