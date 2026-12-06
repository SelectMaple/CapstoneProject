using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Veilya
{
    public class UIManager : MonoBehaviour
    {
        [Header("Player Health")]
        [SerializeField] Image[] healthSegments;

        [Header("Attacks")]
        [SerializeField] Image elementIcon;
        [SerializeField] Sprite fireIcon;
        [SerializeField] Sprite lightningIcon;
        [SerializeField] Color fireColor = Color.red;
        [SerializeField] Color yellowColor = Color.yellow;

        [Header("Shield")]
        [SerializeField] GameObject shieldIcon;
        [SerializeField] Image shieldImage;
        [SerializeField] TMP_Text shieldDurability;
        [SerializeField] Color shieldReady = Color.white;

        [Header("Double Jump")]
        [SerializeField] GameObject doubleJumpIcon;
        [SerializeField] Image doubleJumpImage;
        [SerializeField] Color doubleJumpReady = Color.green;

        [Header("Cooldown Color")]
        [SerializeField] Color cooldownColor = Color.grey;


        [Header("Notifications")]
        [SerializeField] GameObject upgradeNotif;
        [SerializeField] TMP_Text upgradeName;
        [SerializeField] TMP_Text upgradeDesc;
        [SerializeField] TMP_Text upgradeButton;
        [SerializeField] float timerNotif = 3f;


        [Header("MenuUI")]
        [SerializeField] GameObject gameOverPanel;
        [SerializeField] GameObject pauseMenuPanel;
        [SerializeField] GameObject gameEndPanel;
        [SerializeField] TMP_Text relicCount;
        
        
        UpgradeManager upgradeManager;
        PlayerController player;
        PlayerJump playerJump;


        void Start()
        { 

            player = FindAnyObjectByType<PlayerController>();


            if (player == null)
            {
                Debug.LogError("PlayerController wasn't found");
                return;
            }

            upgradeManager = player.GetComponentInChildren<UpgradeManager>();
            playerJump = player.GetComponent<PlayerJump>();

            if (upgradeManager != null)
            {
                bool hasShieldUpgrade = upgradeManager.HasUpgrade(UpgradeType.Shield);
                shieldIcon.SetActive(hasShieldUpgrade);

                bool hasDoubleJumpUpgrade = upgradeManager.HasUpgrade(UpgradeType.DoubleJump);
                doubleJumpIcon.SetActive(hasDoubleJumpUpgrade);

                upgradeManager.OnUpgradeCollected += OnUpgradeCollected;
            }

            if (player.PlayerShield != null)
            {
                player.PlayerShield.OnShieldStateChanged += UpdateShield;

                if (upgradeManager != null && upgradeManager.HasUpgrade(UpgradeType.Shield))
                {
                    UpdateShield();
                }
                
            }

            if (playerJump != null)
            {
                playerJump.OnDoubleJumpStateChanged += UpdateDoubleJump;

                if (upgradeManager != null && upgradeManager.HasUpgrade(UpgradeType.DoubleJump))
                {
                    UpdateDoubleJump();
                }
            }

            player.PlayerHealth.OnHealthUpdate += UpdateHealthBar;
            player.OnElementChanged += UpdateElementIcon;

            UpdateHealthBar(player.PlayerHealth.GetHealth());
            UpdateElementIcon(player.CurrentElement);

            ShowUpgradeNotifications("Controls", "W/A/S/D - Move\n" + "SPACEBAR - Jump\n" + "Left Mouse Button - Shoot Fireball\n", "Traverse this world and reach the end");


        }

        void UpdateHealthBar(float currentHealth)
        {
            int remainingHealth = Mathf.CeilToInt(currentHealth / 10f);

            for (int i = 0; i < healthSegments.Length; i++)
            {
                healthSegments[i].enabled = i < remainingHealth;
            }
        }

        void UpdateElementIcon(PlayerElements element)
        {
            switch (element)
            {
                case PlayerElements.Fire: elementIcon.sprite = fireIcon;
                    elementIcon.color = fireColor;
                    break;
                case PlayerElements.Lightning: elementIcon.sprite = lightningIcon;
                    elementIcon.color = yellowColor; 
                    break;
            }
        }

        void UpdateShield()
        {
            Shield shield = player.PlayerShield;

            if (shield == null)
                return;

            shieldDurability.text = shield.hitRemaining.ToString();

            if (shield.IsOnCooldown)
                shieldImage.color = cooldownColor;
            else
                shieldImage.color = shieldReady;
        }

        void UpdateDoubleJump()
        {
            if (playerJump == null)
                return;

            if (playerJump.CanDoubleJump)
                doubleJumpImage.color = doubleJumpReady;
            else
                doubleJumpImage.color = cooldownColor;
        }

        void UpdateRelicCount()
        {
            int collected = RelicManager.Instance.RelicCount;
            int total = RelicManager.Instance.TotalRelic;

            relicCount.text = "Relics: " + collected + "/" + total;
        }

        void OnUpgradeCollected(UpgradeType upgrade)
        {
            switch (upgrade)
            {
                case UpgradeType.Shield: 
                        shieldIcon.SetActive(true);
                        UpdateShield();
                    ShowUpgradeNotifications("Energy Shield Unlocked", "Gain an energy shield to protect yourself from enemy attacks", "Press 3 to activate. Lasts until durability is 0, then needs recharging to reactivate.");
                    break;

                case UpgradeType.DoubleJump:
                    doubleJumpIcon.SetActive(true);
                    UpdateDoubleJump();
                    ShowUpgradeNotifications("Double Jump Unlocked", "Gain a pair of booster boots. You can now jump a second time while in midair", "Press spacebar while in midair. Can only use once while in midair.");
                    break;

                case UpgradeType.LightningAttack:
                    ShowUpgradeNotifications("Lightning Wand Unlocked", "Gain a mysterious wand with the power to control thunder and lightning.", "Press 2 to switch between the Fire wand and Lightning Wand. Lightning is good for enemies in high places.");
                    break;

            }
            
        }

        public void ShowUpgradeNotifications(string name, string desc, string button)
        {
            upgradeName.text = name;
            upgradeDesc.text = desc;
            upgradeButton.text = button;

            upgradeNotif.SetActive(true);

            CancelInvoke(nameof(HideUpgradeNotification));

            Invoke(nameof(HideUpgradeNotification), timerNotif);
        }

        void HideUpgradeNotification()
        {
            upgradeNotif.SetActive(false);
        }

        public void ShowBossDestroyedNotification(string name, string desc, string button)
        {
            ShowUpgradeNotifications(name, desc, button);
        }


        public void ShowPauseMenu()
        {
            UpdateRelicCount();
            relicCount.gameObject.SetActive(true);
            pauseMenuPanel.SetActive(true);
        }

        public void ShowGameEnd()
        {
            UpdateRelicCount();
            relicCount.gameObject.SetActive(true);
            gameEndPanel.SetActive(true);
        }

        public void ShowGameOver()
        {
            UpdateRelicCount();
            relicCount.gameObject.SetActive(true);
            gameOverPanel.SetActive(true);
        }

        public void HideMenu()
        {
            pauseMenuPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            gameEndPanel.SetActive(false);

            relicCount.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (player != null)
            {
                player.PlayerHealth.OnHealthUpdate -= UpdateHealthBar;
                player.OnElementChanged -= UpdateElementIcon;

                if (player.PlayerShield != null)
                {
                    player.PlayerShield.OnShieldStateChanged -= UpdateShield;
                }
            }

            if (upgradeManager != null)
            {
               upgradeManager.OnUpgradeCollected -= OnUpgradeCollected; 
            }

            if (playerJump != null)
            {
                playerJump.OnDoubleJumpStateChanged -= UpdateDoubleJump;
            }
            
        }
    }
}
