using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombExplosionEffect : MonoBehaviour, IEffect
{
    public void Spawn(Vector3 position, Quaternion rotation)
    {
        GameObject obj = Instantiate(gameObject, position, rotation);
        obj.SetActive(true);
    }
}
