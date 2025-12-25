using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombDamageSender : DamageSender
{
    protected override void ColliderSendDamage(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player") return;
        DamageReceiver damageReceiver = collision.gameObject.GetComponent<DamageReceiver>();
        damageReceiver.ReceiveDamage(damageDealt);
    }
}
