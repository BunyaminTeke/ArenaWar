using UnityEngine.SceneManagement;
using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health[] enemies;
    public int TotalEnemyCount => enemies.Length;
    private bool isGameOver;

    [SerializeField] private PlayerMovements playerMovements;
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Rigidbody playerRigidbody;



    [Header("UI References")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private GameObject crosshair;

    private int remainingEnemyCount;
    public int RemainingEnemyCount => remainingEnemyCount;

    public event Action OnEnemyCountChanged;

    private void Awake()
    {
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
        remainingEnemyCount = enemies.Length;
    }
    void Update()
    {
        if (!isGameOver)
        {
            HandleGameState();
        }

    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    private bool AreAllEnemiesDead()
    {
        return remainingEnemyCount == 0;
    }

    private void HandleGameState()
    {
        if (playerHealth.IsDead)
        {
            LoseGame();
            return;
        }
        
        if (AreAllEnemiesDead())
            WinGame();
        
    }

    private void WinGame()
    {
        
        isGameOver = true;
        victoryPanel.SetActive(true);
        StopGameplay();
    }

    private void LoseGame()
    {
        isGameOver = true;
        defeatPanel.SetActive(true);
        StopGameplay();
    }

    private void StopGameplay()
    {
        crosshair.SetActive(false);
        playerMovements.enabled = false;
        playerWeapon.enabled = false;
        cameraController.enabled = false;
        playerRigidbody.linearVelocity = Vector3.zero;
        playerRigidbody.angularVelocity = Vector3.zero;


        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnEnable()
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].OnDeath += MinusEnemyCount;
        }
    }
    private void OnDisable()
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].OnDeath -= MinusEnemyCount;
        }
    }

    private void MinusEnemyCount()
    {
        remainingEnemyCount--;
        OnEnemyCountChanged?.Invoke();
    }
}
