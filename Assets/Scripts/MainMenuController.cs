using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public string gameSceneName = "Boxing_Scene";

    [Header("Transition UI")]
    public GameObject announcementPanel;
    public RectTransform panelRect;
    public TextMeshProUGUI announcementText;
    public float visibleYPos = 0f;
    public float slideDuration = 0.5f;

    private void Start()
    {
        if (announcementPanel != null) announcementPanel.SetActive(false);
    }

    public void StartGame()
    {
        ChessBoxingManager.isJustLoadedFromMenu = true; 
        Time.timeScale = 1f;

        if (announcementPanel != null && panelRect != null)
        {
            announcementPanel.SetActive(true);
            if (announcementText != null) announcementText.text = "ROUND 1 - CHESS";
 
            LeanTween.moveY(panelRect, visibleYPos, slideDuration).setEase(LeanTweenType.easeOutBounce).setOnComplete(() =>
            {
                SceneManager.LoadSceneAsync(gameSceneName);
            });
        }
        else
        {
            SceneManager.LoadSceneAsync(gameSceneName);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}