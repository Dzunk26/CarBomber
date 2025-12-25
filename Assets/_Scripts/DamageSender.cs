using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DamageSender : MonoBehaviour
{
    protected int damageDealt = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        this.ColliderSendDamage(collision);
    }

    protected abstract void ColliderSendDamage(Collider2D collision);
}
