using Enemy;
using Giant;
using Player;
using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    [SerializeField] private Throw throwScript;

    [SerializeField] private PlayerInstance playerInstance;
    [SerializeField] private GiantInstance giantInstance;
    [SerializeField] private WeaponHit weaponHit;
    [SerializeField] private EnemyInstance enemyInstance;
    
    [SerializeField] private PlayInGameSound playInGameSound;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Throw()
    {
        throwScript.ThrowObject();
    }

    public void Heal()
    {
        giantInstance.Giant.Heal(playerInstance.Companion.HealAmount);
        GameManager.Instance.HealsAmount--;
        
        playInGameSound.PlayHealSound();
    }

    public void LoseGame()
    {
        GameManager.Instance.GameOver();
        playerInstance.DestroyInstance();
    }

    public void LoseGame2()
    {
        GameManager.Instance.GameOver();
        giantInstance.DestroyInstance();
    }

    public void DestroyEnemy()
    {
        enemyInstance.DestroyInstance();
    }

    public void ActivateWeapon()
    {
        weaponHit.EnableHitbox();
        
        // check if it is giant who swing with weapon if it is increase attach number by one
        if (weaponHit.transform.parent.TryGetComponent(out GiantInstance gI))
        {
            gI.Giant.AttackNumber++;
            var gate = giantInstance.Giant.GetGateIfClose();
            if (gate != null)
            {
                gate.GetComponent<OpenGate>().Open();
            }
        }
    }

    public void DeactivateWeapon()
    {
        weaponHit.DisableHitbox();
    }
}
