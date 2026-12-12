using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health[] enemies;
    private bool isGameOver;

    [SerializeField] private PlayerMovements playerMovements;
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Rigidbody playerRigidbody;



    [Header("UI References")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private GameObject crosshair;

    private void Awake()
    {
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
    }
    void Update()
    {
        if (!isGameOver)
        {
            HandleGameState();
        }

        return;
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
        for (int i = 0; i < enemies.Length; i++)
        {
            if (!enemies[i].IsDead)
            {
                return false;
            }
        }

        return true;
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
}
