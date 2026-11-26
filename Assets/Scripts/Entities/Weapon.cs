using UnityEngine;

namespace Veilya
{
    public class Weapon
    {
        private string name;
        private float damage;
        private float projectileSpeed;

        

        public Weapon(string _name, float _damage, float _projectileSpeed)
        {
            name = _name;
            damage = _damage;
            projectileSpeed = _projectileSpeed;

        }

        public Weapon() { }

        public void Shoot(Fireball _fireball, Transform _shootPosition, string _targetTag, int _direction)
        {
            Fireball tempFireball = GameObject.Instantiate(_fireball, _shootPosition.position, _shootPosition.rotation);
            tempFireball.SetFireball(damage, _targetTag, projectileSpeed, _direction);
        }
        

        public float GetDamage()
        {
            return damage;
        }
    }
}
