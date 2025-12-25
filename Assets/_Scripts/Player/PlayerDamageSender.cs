using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamageSender : DamageSender
{
    private void Awake()
    {
        damageDealt = 3;
    }

    protected override void ColliderSendDamage(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bomb") return;
        DamageReceiver damageReceiver = collision.gameObject.GetComponent<DamageReceiver>();
        damageReceiver.ReceiveDamage(damageDealt);
    }
}
