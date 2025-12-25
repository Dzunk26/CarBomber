using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DamageReceiver : MonoBehaviour
{
    [SerializeField] protected int hp = 4;

    public int HP
    {
        get => hp;
        set => hp = value;
    }

    protected virtual bool IsDead()
    {
        return hp <= 0;
    }

    public virtual void ReceiveDamage(int damage)
    {
        hp -= damage;
    }
}
