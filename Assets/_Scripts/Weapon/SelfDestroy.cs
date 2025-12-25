using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    public Despawner despawner;
    public float timeDestroy = 0f;

    // Start is called before the first frame update
    private void Start()
    {
        despawner = GetComponent<Despawner>();
        StartCoroutine(DelayDespawn());
    }

    IEnumerator DelayDespawn()
    {
        yield return new WaitForSeconds(timeDestroy);
        despawner.despawn();
    }
}
