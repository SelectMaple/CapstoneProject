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
        [SerializeField] UpgradeManager upgradeManager;
        [SerializeField] Fireball fireball;
        [SerializeField] string targetTag = "Enemy";
        PlayerMovement playerMovement;
        public float tempHealth;


        public Action OnDeath;
        Rigidbody2D playerRB;

        private void Start()
        {
            health = new Health(100f, 10f);
            playerRB = GetComponent<Rigidbody2D>();
            weapon = new Weapon("Player weapon", weaponDamage, projectileSpeed);
            playerMovement = GetComponent<PlayerMovement>();
            upgradeManager = GetComponent<UpgradeManager>();
        }

        void Update()
        {
            if (PlayerInput.Instance.attackPressed)
            {
                Shoot();
            }
        }

        public override void Move(Vector2 direction, Vector2 target) { }

        public override void Shoot()
        {
           weapon.Shoot(fireball, shootPoint, targetTag, playerMovement.facingDirection);
        }

        public override void GetDamage(float damage)
        {
            health.RemoveHealth(damage);
            if (health.GetHealth() <= 0)
                Die();
        }

        public override void Attack(float interval) { }
        public override void Die()
        {
            OnDeath?.Invoke();
            Destroy(gameObject);
        }
    }

}
