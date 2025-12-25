using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamageReceiver : DamageReceiver
{
    public EnemyController enemyController;

    private void Awake()
    {
        this.enemyController = GetComponent<EnemyController>();
    }

    private void Reset()
    {
        this.hp = 3;
    }

    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);

        if (IsDead())
        {
            enemyController.despawner.despawn();
            EffecManager.Instance.PlayEffect("Explosion_B", transform.position, transform.rotation);
        }
    }
}
