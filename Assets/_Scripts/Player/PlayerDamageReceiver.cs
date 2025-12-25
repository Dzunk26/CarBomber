using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamageReceiver : DamageReceiver
{
    public override void ReceiveDamage(int damage)
    {
        base.ReceiveDamage(damage);
        if (IsDead()) 
        {
            PlayerController.instance.playerMovement.StopMovement();
            UIManager.Instance.OnGameOver();
        }
    }
}
