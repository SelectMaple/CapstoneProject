using UnityEngine;

namespace Veilya
{
    public class Weapon
    {
        private string name;
        private float damage;
        private float projectileSpeed;



        public Weapon(string _name, float _projectileSpeed, float _damage)
        {
            name = _name;
            damage = _damage;
            projectileSpeed = _projectileSpeed;

        }

        public Weapon() { }

        public void ShootProjectile(Projectile _projectilePrefab, Transform _shootPosition, int _direction, string _targetTag)
        {
            Projectile projectile = GameObject.Instantiate(_projectilePrefab, _shootPosition.position, _shootPosition.rotation);

            projectile.SetProjectile(_direction, _targetTag);
        }

        public void LightningStrike(Lightning _lightning, Transform _shootPosition, int _direction, float _damage)
        {
            Lightning tempLightning = GameObject.Instantiate(_lightning, _shootPosition.position, Quaternion.identity);
            tempLightning.SetLightning(_damage, _direction);
        }


        public float GetDamage()
        {
            return damage;
        }

        
    }
}
