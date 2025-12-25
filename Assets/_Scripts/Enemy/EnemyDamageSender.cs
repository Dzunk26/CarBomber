using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamageSender : DamageSender
{
    protected override void ColliderSendDamage(Collider2D collision)
    {
        DamageReceiver damageReceiver = collision.gameObject.GetComponent<DamageReceiver>();
        damageReceiver.ReceiveDamage(damageDealt);
    }
}
