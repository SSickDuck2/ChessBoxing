using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.SceneManagement;
using StarterAssets; 

public class GameUIManager : MonoBehaviour
{
    [Header("Player HUD")]
    public BoxingStats playerStats;
    public Image playerHPBarMain;   
    public Image playerHPBarFollow; 
    public Image playerStaminaBar;  

    [Header("Enemy HUD")]
    public BoxingStats enemyStats;
    public Image enemyHPBarMain;    
    public Image enemyHPBarFollow;  
    public Image enemyStaminaBar;   

    [Header("Timer HUD")]
    public TextMeshProUGUI timerText; 

    [Header("Announcement Panel")]
    public GameObject announcementPanel; 
    public RectTransform panelRect;      
    public TextMeshProUGUI announcementText; 
    public TextMeshProUGUI resultText;   
    public TextMeshProUGUI reasonText;   
    
    [Header("Button")]
    public GameObject returnButton;
    public GameObject replayButton;
    
    [Header("UI Containers")]
    public GameObject playerStatsContainer;
    public GameObject enemyStatsContainer;
    
    public float slideDuration = 0.5f;   
    private float hiddenYPos = 1200f;    
    private float visibleYPos = 0f;      
    public enum MatchResult { Victory, Defeat, Draw }
    
private void Awake()
    {
        // DontDestroyOnLoad(this.gameObject);
        
        if (panelRect != null)
        {
            panelRect.anchoredPosition = new Vector2(panelRect.anchoredPosition.x, hiddenYPos);
            announcementPanel.SetActive(false);
        }
    }

    private void Update()
    {
           
        UpdateHealthBars();
        UpdateStaminaBars();
    }

    private void UpdateHealthBars()
    {
        float followSpeed = 3f;
        if (playerStats != null && playerHPBarMain != null && playerHPBarFollow != null)
        {
            float targetFill = playerStats.currentHP / playerStats.maxHP;
            playerHPBarMain.fillAmount = targetFill; 
            playerHPBarFollow.fillAmount = playerHPBarFollow.fillAmount > targetFill ? Mathf.Lerp(playerHPBarFollow.fillAmount, targetFill, Time.deltaTime * followSpeed) : targetFill; 
        }

        if (enemyStats != null && enemyHPBarMain != null && enemyHPBarFollow != null)
        {
            float targetFill = enemyStats.currentHP / enemyStats.maxHP;
            enemyHPBarMain.fillAmount = targetFill; 
            enemyHPBarFollow.fillAmount = enemyHPBarFollow.fillAmount > targetFill ? Mathf.Lerp(enemyHPBarFollow.fillAmount, targetFill, Time.deltaTime * followSpeed) : targetFill; 
        }
    }

    private void UpdateStaminaBars()
    {
        float staminaLerpSpeed = 10f;
        if (playerStats != null && playerStaminaBar != null)
            playerStaminaBar.fillAmount = Mathf.Lerp(playerStaminaBar.fillAmount, playerStats.currentStamina / playerStats.maxStamina, Time.deltaTime * staminaLerpSpeed);

        if (enemyStats != null && enemyStaminaBar != null)
            enemyStaminaBar.fillAmount = Mathf.Lerp(enemyStaminaBar.fillAmount, enemyStats.currentStamina / enemyStats.maxStamina, Time.deltaTime * staminaLerpSpeed);
    }

    public void UpdateTimerDisplay(float currentTime)
    {
        if (timerText != null)
        {
            int totalSeconds = Mathf.CeilToInt(Mathf.Max(0, currentTime));
            timerText.text = totalSeconds.ToString();
            timerText.color = (currentTime <= 10f) ? Color.red : Color.white;
        }
    }
    
    public void ShowGameIntro(string announcement, System.Action onPanelFullyDown = null, System.Action onSequenceFinished = null)
    {
        if (announcementPanel == null || panelRect == null) return;

        announcementText.text = announcement;
        if (resultText != null) resultText.gameObject.SetActive(false);
        if (reasonText != null) reasonText.gameObject.SetActive(false);
        if (returnButton != null) returnButton.SetActive(false);
        if (replayButton != null) replayButton.SetActive(false);

        // BẬT LÊN LÀ BẢNG NẰM SẴN Ở GIỮA MÀN HÌNH LUÔN
        announcementPanel.SetActive(true);
        panelRect.anchoredPosition = new Vector2(panelRect.anchoredPosition.x, visibleYPos); 

        Time.timeScale = 0f; 

        // GỌI LỆNH XẾP BÀN CỜ NGAY LẬP TỨC VÌ BẢNG ĐANG CHE MÀN HÌNH
        onPanelFullyDown?.Invoke();

        // Đợi 1.5s rồi kéo lên để lộ diện ván cờ!
        LeanTween.moveY(panelRect, hiddenYPos, slideDuration).setDelay(1.5f).setEase(LeanTweenType.easeInBack).setIgnoreTimeScale(true).setOnComplete(() =>
        {
            announcementPanel.SetActive(false);
            
            LeanTween.delayedCall(1f, () => 
            {
                Time.timeScale = 1f; 
                onSequenceFinished?.Invoke(); 
            }).setIgnoreTimeScale(true);
        });
    }

    public void ShowRoundAnnouncement(string announcement, System.Action onPanelFullyDown = null, System.Action onSequenceFinished = null)
    {
        if (announcementPanel == null || panelRect == null) return;

        announcementText.text = announcement;
        if (resultText != null) resultText.gameObject.SetActive(false);
        if (reasonText != null) reasonText.gameObject.SetActive(false);
        if (returnButton != null) returnButton.SetActive(false);
        if (replayButton != null) replayButton.SetActive(false);

        announcementPanel.SetActive(true);
        panelRect.anchoredPosition = new Vector2(panelRect.anchoredPosition.x, hiddenYPos); 
        
        Time.timeScale = 0f;

        LeanTween.delayedCall(1f, () => 
        {
            if (AudioManager.instance != null && AudioManager.instance.bellClip != null) 
                AudioManager.instance.PlaySFX(AudioManager.instance.bellClip);
            
            LeanTween.moveY(panelRect, visibleYPos, slideDuration).setEase(LeanTweenType.easeOutBounce).setIgnoreTimeScale(true).setOnComplete(() =>
            {
                onPanelFullyDown?.Invoke();

                LeanTween.moveY(panelRect, hiddenYPos, slideDuration).setDelay(1.5f).setEase(LeanTweenType.easeInBack).setIgnoreTimeScale(true).setOnComplete(() =>
                {
                    announcementPanel.SetActive(false);
                    
                    LeanTween.delayedCall(1f, () => 
                    {
                        Time.timeScale = 1f; 
                        
                        onSequenceFinished?.Invoke(); 

                    }).setIgnoreTimeScale(true);
                });
            });
        }).setIgnoreTimeScale(true);
    }

    public void ShowGameOver(MatchResult result, string reason)
    {
        if (announcementPanel == null || panelRect == null) return;

        announcementText.text = "MATCH FINISHED!";
        
        if (resultText != null) 
        {
            resultText.gameObject.SetActive(true);
            
            switch (result)
            {
                case MatchResult.Victory:
                    resultText.text = "VICTORY!";
                    resultText.color = Color.green;
                    break;
                case MatchResult.Defeat:
                    resultText.text = "DEFEAT!";
                    resultText.color = Color.red;
                    break;
                case MatchResult.Draw:
                    resultText.text = "DRAW!";
                    resultText.color = Color.yellow;
                    break;
            }
        }
        
        if (reasonText != null)
        {
            reasonText.gameObject.SetActive(true);
            reasonText.text = reason;
        }

        if (returnButton != null) returnButton.SetActive(true);
        if (replayButton != null) replayButton.SetActive(true);

        announcementPanel.SetActive(true);
        panelRect.anchoredPosition = new Vector2(panelRect.anchoredPosition.x, hiddenYPos);
        
        Time.timeScale = 0f; 
        
        LeanTween.delayedCall(1f, () => 
        {
            if (AudioManager.instance != null && AudioManager.instance.bellClip != null) 
                AudioManager.instance.PlaySFX(AudioManager.instance.bellClip);

            LeanTween.moveY(panelRect, visibleYPos, slideDuration).setEase(LeanTweenType.easeOutBounce).setIgnoreTimeScale(true);
        }).setIgnoreTimeScale(true);
    }
    
    public void ToggleBoxingHUD(bool isBoxingMode)
    {
        if (playerStatsContainer != null) playerStatsContainer.SetActive(isBoxingMode);
        if (enemyStatsContainer != null) enemyStatsContainer.SetActive(isBoxingMode);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Menu_Screen"); 
    }

    public void ReplayGame()
    {
        Time.timeScale = 1f; 
        
        LeanTween.cancelAll(); 
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}