using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyDieEffect : MonoBehaviour, IEffect
{

    public void Spawn(Vector3 position, Quaternion rotation)
    {
        GameObject obj = Instantiate(gameObject, position, rotation);
        Shake();
        obj.SetActive(true);
    }

    private void Shake(float duration = 0.35f, float strength = 1f)
    {
        Camera.main.transform.DOShakePosition(duration, strength, 20, 90, false, true)
                .SetUpdate(true); // quan tr?ng: dùng unscaled time n?u có slow-mo    
    }
}
