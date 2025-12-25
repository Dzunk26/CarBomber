using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;
    public PlayerDamageReceiver dmgReceiver;
    public PlayerMoverment playerMovement;
    public PlayerInput input;

    private void Awake()
    {
        PlayerController.instance = this;
        input = GetComponent<PlayerInput>();
        dmgReceiver = GetComponent<PlayerDamageReceiver>();
        playerMovement = GetComponent<PlayerMoverment>();

        playerMovement.input = input;
    }
}
