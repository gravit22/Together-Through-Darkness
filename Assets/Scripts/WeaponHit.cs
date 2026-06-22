using System;
using UnityEngine;
using System.Collections.Generic;
using Enemy;
using Giant;
using Player;

public class WeaponHit : MonoBehaviour
{
    [SerializeField] private GameObject weaponHolder;
    [SerializeField] private PlayInGameSound playInGameSound;
    private readonly HashSet<Collider> _alreadyHit = new HashSet<Collider>(); // prevent multi-hits in one swing
    private int _damage = 0;

    public void EnableHitbox()
    {
        ExtractDamage();
        GetComponent<Collider>().enabled = true;
        _alreadyHit.Clear();
    }

    public void DisableHitbox()
    {
        GetComponent<Collider>().enabled = false;
    }

    private void ExtractDamage()
    {
        if (weaponHolder.TryGetComponent(out GiantInstance giantInstance))
        {
            _damage = giantInstance.Giant.attackDamage;
        }

        if (weaponHolder.TryGetComponent(out EnemyInstance enemyInstance))
        {
            _damage = enemyInstance.Enemy.attackDamage;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (_alreadyHit.Contains(other)) return;
        
        // Play sound depending on weapon owner
        if (weaponHolder.TryGetComponent(out GiantInstance gI))
        {
            playInGameSound.PlayEnemyImpact();
        }

        if (weaponHolder.TryGetComponent(out EnemyInstance eI))
        {
            playInGameSound.PlayGiantImpact();
        }
        
        if (other.gameObject != weaponHolder)
        {
            if (other.gameObject.TryGetComponent(out PlayerInstance playerInstance))
            {
                playerInstance.Companion.TakeDamage(_damage);
                _alreadyHit.Add(other);
            }

            if (other.gameObject.TryGetComponent(out EnemyInstance enemyInstance))
            {
                enemyInstance.Enemy.TakeDamage(_damage);
                _alreadyHit.Add(other);
            }

            if (other.gameObject.TryGetComponent(out GiantInstance giantInstance))
            {
                giantInstance.Giant.TakeDamage(_damage, weaponHolder.transform.position);
                _alreadyHit.Add(other);
            }

            if (other.gameObject.TryGetComponent(out BreakableInstance breakableInstance))
            {
                breakableInstance.Breakable.TakeDamage(_damage);
                _alreadyHit.Add(other);
            }
        }
    }
}
