using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadDespawner : MonoBehaviour
{
    private float distance = 0f;

    private void FixedUpdate()
    {
        this.UpdateRoad();
    }

    public void UpdateRoad()
    {
        distance = Vector2.Distance(PlayerController.instance.transform.position, transform.position);
        if (distance > 40f)
        {
            Despawn();
        }
    }

    public void Despawn()
    {
        Destroy(gameObject);
    }
}
