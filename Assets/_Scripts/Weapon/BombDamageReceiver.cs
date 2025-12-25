using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombDamageReceiver : DamageReceiver
{
    private void Reset()
    {
        this.hp = 1;
    }

    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);

        if (IsDead())
        {
            EffecManager.Instance.PlayEffect("Explosion_A", transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
