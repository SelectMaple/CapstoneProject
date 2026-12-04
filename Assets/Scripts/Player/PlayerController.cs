using UnityEngine;
using System;

namespace Veilya
{
    public class PlayerController : PlayableObjects
    {
        [SerializeField] Camera cam;
        [SerializeField] float weaponDamage = 100f;
        [SerializeField] float projectileSpeed = 10f;
        [SerializeField] Transform shootPoint;
        UpgradeManager upgradeManager;
        [SerializeField] Projectile fireball;
        [SerializeField] Lightning lightning;
        [SerializeField] Shield shieldPrefab;
        Shield shield;
        PlayerElements currentElement = PlayerElements.Fire;
        [SerializeField] string targetTag = "Enemy";
        PlayerMovement playerMovement;
        public float tempHealth;

        public Health PlayerHealth => health;
        public PlayerElements CurrentElement => currentElement;
        public Shield PlayerShield => shield;
        public Action<PlayerElements> OnElementChanged;


        public Action OnDeath;
        Rigidbody2D playerRB;

        private void Awake()
        {
            health = new Health(100f, 10f);
            playerRB = GetComponent<Rigidbody2D>();
            weapon = new Weapon("Player weapon", projectileSpeed, weaponDamage);
            playerMovement = GetComponent<PlayerMovement>();
            upgradeManager = GetComponentInChildren<UpgradeManager>();

            shield = Instantiate(shieldPrefab, transform);
            shield.transform.localPosition = Vector3.zero;
            shield.transform.localRotation = Quaternion.identity;
        }

        void Start()
        {
        }

        void Update()
        {
            if (PlayerInput.Instance.attackPressed)
            {
                ElementAttack();
            }
            if (PlayerInput.Instance.elementSwitchPressed)
            {
                SwitchMode();
            }
            if (shield != null && PlayerInput.Instance.shieldPressed && upgradeManager.HasUpgrade(UpgradeType.Shield))
            {
                shield.ShieldActivate();    
            }

        }

        public override void Move(Vector2 direction, Vector2 target) { }

        public override void Shoot()
        {
           weapon.ShootProjectile(fireball, shootPoint, targetTag, playerMovement.facingDirection);
        }
        public void LightningAttack()
        {
            weapon.LightningStrike(lightning, transform, playerMovement.facingDirection, 10f);
        }

        public override void GetDamage(float damage)
        {
            if (shield != null && shield.IsActive)
            {
                shield.ShieldHit();
                Debug.Log("Damage blocked!");
                return;
            }

            Debug.Log("Damage received" + damage);
            Debug.Log("Health before" + health.GetHealth());
            health.RemoveHealth(damage);
            Debug.Log("Health after" + health.GetHealth());
            if (health.GetHealth() <= 0)
                Die();
        }

        public override void Attack(float interval) { }

        void ElementAttack()
        {
            switch (currentElement)
            {
                case PlayerElements.Fire: Shoot();
                    break;
                case PlayerElements.Lightning: LightningAttack();
                    break;
            }
        }
        public override void Die()
        {
            OnDeath?.Invoke();
            Destroy(gameObject);
        }

        void SwitchMode()
        {
            if (!upgradeManager.HasUpgrade(UpgradeType.LightningAttack))
                return;

            currentElement = currentElement == PlayerElements.Fire ? PlayerElements.Lightning : PlayerElements.Fire;
            Debug.Log("Element changed to " + currentElement);

            OnElementChanged?.Invoke(currentElement);

        }

    }

}
