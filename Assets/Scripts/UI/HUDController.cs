using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{

    [Header("Player References")]
    [SerializeField] private Health playerHealth;

    [Header("Health UI")]
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthText;

    [Header("Stamina UI")]
    [SerializeField] private PlayerMovements playerMovements;
    [SerializeField] private Image staminaFill;
    [SerializeField] private TMP_Text staminaText;


    [Header("Weapon UI")]
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text reloadText;

    [Header("Enemy UI")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text enemyCountText;

    private void Start()
    {
        UpdateEnemyUI();
    }

    void Update()
    {
        UpdateHealthUI();
        UpdateStaminaUI();
        UpdateWeaponUI();
    }

    private void UpdateEnemyUI()
    {
        enemyCountText.text = $"ENEMIES REMAINING: {gameManager.RemainingEnemyCount} / {gameManager.TotalEnemyCount}";
    }

    private void UpdateWeaponUI()
    {
        reloadText.gameObject.SetActive(playerWeapon.IsReloading);

        ammoText.text = $"{playerWeapon.CurrentAmmo} / {playerWeapon.ReserveAmmo} ";

    }

    private void UpdateStaminaUI()
    {   
        staminaFill.fillAmount = playerMovements.Stamina / playerMovements.MaxStamina;
        staminaText.text = $"STAMINA: {Mathf.CeilToInt(playerMovements.Stamina)} / {playerMovements.MaxStamina}";
    }

    private void UpdateHealthUI()
    {
        healthFill.fillAmount = playerHealth.CurrentHealth / playerHealth.MaxHealth;

        healthText.text = $"HEALTH: {Mathf.CeilToInt(playerHealth.CurrentHealth)} / {playerHealth.MaxHealth}";
    }

    private void OnEnable()
    {
        gameManager.OnEnemyCountChanged += UpdateEnemyUI;
    }

    private void OnDisable()
    {
        gameManager.OnEnemyCountChanged -= UpdateEnemyUI;
    }
}
