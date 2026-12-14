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
    [SerializeField] private GameObject hud;
    private int remainingEnemyCount;
    public int RemainingEnemyCount => remainingEnemyCount;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource resultAudioSource;

    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private AudioClip defeatClip;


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
        {

            WinGame();
        }
        
    }

    private void WinGame()
    {
        resultAudioSource.PlayOneShot(victoryClip);

        isGameOver = true;
        victoryPanel.SetActive(true);
        StopGameplay();
    }

    private void LoseGame()
    {

        resultAudioSource.PlayOneShot(defeatClip);

        isGameOver = true;
        defeatPanel.SetActive(true);
        StopGameplay();
    }

    private void StopGameplay()
    {
        musicAudioSource.Stop();

        hud.SetActive(false);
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
