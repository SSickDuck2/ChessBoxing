using UnityEngine;
using System.Collections;

public class ChessBoxingManager : MonoBehaviour
{
    public enum GameMode { Boxing, Chess, GameOver }
    
    [Header("Round Settings")]
    public GameMode currentMode = GameMode.Boxing;
    public int currentRound = 1;
    public int maxRounds = 5;

    [Header("Timer Settings")]
    public float boxingTime = 30f; 
    public float chessTime = 30f; 
    private float timeRemaining;

    [Header("Visibility Management")]
    public GameObject chessBoardRoot; 
    public GameObject playerRoot;     
    public GameObject enemyRoot;      
    
    [Header("Boxing Positions")]
    private Vector3 playerStartPos;
    private Quaternion playerStartRot;
    private Vector3 enemyStartPos;
    private Quaternion enemyStartRot;

    [Header("Camera Management")]
    public GameObject boxingCamera;   
    public GameObject chessCamera;    

    [Header("Global UI Management")]
    public GameUIManager uiManager; 
    
    private bool isTransitioning = false;
    private bool isGameOver = false;
    public static bool isJustLoadedFromMenu = false;

    private void Start()
    {
        currentRound = 1;
        isTransitioning = true;
        isGameOver = false;
        
        if (playerRoot != null)
        {
            playerStartPos = playerRoot.transform.position;
            playerStartRot = playerRoot.transform.rotation;
        }

        if (enemyRoot != null)
        {
            enemyStartPos = enemyRoot.transform.position;
            enemyStartRot = enemyRoot.transform.rotation;
        }
            
        if (playerRoot != null) playerRoot.SetActive(false);
        if (enemyRoot != null) enemyRoot.SetActive(false);
        
        StartChessRound();
    }

    private void Update()
    {
        if (isGameOver || isTransitioning) return; 

        timeRemaining -= Time.deltaTime;
        
        if (uiManager != null) uiManager.UpdateTimerDisplay(timeRemaining);
        
        // if (Input.GetKeyDown(KeyCode.L))
        // {
        //     Debug.Log("Cheat kích hoạt: Tự động thua!");
        //     EnemyWinsMatch("CHECKMATE!");
        //     return;
        // }
        
        if (timeRemaining <= 0)
        {
            EndRound();
        }
    }

    private void EndRound()
    {
        timeRemaining = 0;
        SwitchMode();
    }

    private void SwitchMode()
    {
        if (currentRound >= maxRounds) 
        {
            EndGame();
            return;
        }

        currentRound++;

        if (currentMode == GameMode.Boxing) 
        {
            StartChessRound();
        }
        else
        {
            StartBoxingRound();
        }
    }


    private void StartBoxingRound()
    {
        isTransitioning = true;

        if (uiManager != null) 
        {
            uiManager.ShowRoundAnnouncement(
                "ROUND " + currentRound + " - BOXING", 
                
                () => {
                    currentMode = GameMode.Boxing;
                    timeRemaining = boxingTime;
                    
                    ChessManager manager = FindObjectOfType<ChessManager>();
                    if (manager != null) manager.ResetSelectionAndHighlights();
                    
                    if (uiManager != null) uiManager.ToggleBoxingHUD(true); 

                    ResetCharactersPosition();

                    if (chessBoardRoot != null) chessBoardRoot.SetActive(false);
                    if (playerRoot != null) playerRoot.SetActive(true);
                    if (enemyRoot != null) enemyRoot.SetActive(true);

                    if (chessCamera != null) chessCamera.SetActive(false);
                    if (boxingCamera != null) boxingCamera.SetActive(true);
                    
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                },
                
                () => {
                    isTransitioning = false;
                }
            );
        }
    }


    private void StartChessRound()
    {
        isTransitioning = true; 

        if (uiManager != null) 
        {
            System.Action setupChessScene = () => {
                currentMode = GameMode.Chess;
                timeRemaining = chessTime;
                
                if (uiManager != null) uiManager.ToggleBoxingHUD(false); 

                if (chessBoardRoot != null) chessBoardRoot.SetActive(true);
                if (playerRoot != null) playerRoot.SetActive(false);
                if (enemyRoot != null) enemyRoot.SetActive(false);

                if (boxingCamera != null) boxingCamera.SetActive(false);
                if (chessCamera != null) chessCamera.SetActive(true);

                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            };

            System.Action finishTransition = () => {
                isTransitioning = false; 
            };

            if (currentRound == 1 && isJustLoadedFromMenu)
            {
                isJustLoadedFromMenu = false; 
                uiManager.ShowGameIntro("ROUND " + currentRound + " - CHESS", setupChessScene, finishTransition);
            }
            else
            {
                uiManager.ShowRoundAnnouncement("ROUND " + currentRound + " - CHESS", setupChessScene, finishTransition);
            }
        }
    }
    
    public void PlayerWinsMatch(string reason)
    {
        currentMode = GameMode.GameOver;
        isGameOver = true;
        LockGameObjects();
        if (uiManager != null) uiManager.ShowGameOver(GameUIManager.MatchResult.Victory, reason);
    }

    public void EnemyWinsMatch(string reason)
    {
        currentMode = GameMode.GameOver;
        isGameOver = true;
        LockGameObjects();
        if (uiManager != null) uiManager.ShowGameOver(GameUIManager.MatchResult.Defeat, reason);
    }
    
    public void DrawMatch(string reason)
    {
        currentMode = GameMode.GameOver;
        isGameOver = true;
        LockGameObjects();
        if (uiManager != null) uiManager.ShowGameOver(GameUIManager.MatchResult.Draw, reason);
    }

    private void EndGame()
    {
        DrawMatch("End of " + maxRounds + " Rounds. It's a Tie!");
    }
    
    private void LockGameObjects()
    {
        if (playerRoot != null) playerRoot.SetActive(false);
        if (enemyRoot != null) enemyRoot.SetActive(false);
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    
    private void ResetCharactersPosition()
    {
        if (playerRoot != null)
        {
            CharacterController playerController = playerRoot.GetComponent<CharacterController>();
            if (playerController != null) playerController.enabled = false;
            
            playerRoot.transform.position = playerStartPos;
            playerRoot.transform.rotation = playerStartRot;
            
            if (playerController != null) playerController.enabled = true;
        }
        
        if (enemyRoot != null)
        {
            CharacterController enemyController = enemyRoot.GetComponent<CharacterController>();
            if (enemyController != null) enemyController.enabled = false;

            enemyRoot.transform.position = enemyStartPos;
            enemyRoot.transform.rotation = enemyStartRot;
            
            if (enemyController != null) enemyController.enabled = true;
        }
    }
}